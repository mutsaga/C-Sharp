# ChatApp

간단한 TCP 기반 멀티룸 채팅 예제 프로젝트입니다. 서버(`ChatServer`)와 윈도우 폼 클라이언트(`ChatClient`)로 구성되어 있으며, 네트워크 메시지는 `Network/Packet.cs`에 정의된 `Packet` 객체를 JSON으로 직렬화하여 주고받습니다.

---

## 주요 목표

- 교육·실습용으로 설계된 간단한 채팅 시스템
- 방(Room) 단위의 채팅과 룸 목록 관리
- `System.Text.Json` 기반의 직렬화/역직렬화 예제

---

## 프로젝트 구조

- `ChatServer/` - .NET 10 기반 콘솔 TCP 서버
- `ChatClient/` - .NET Framework(Windows Forms) 클라이언트
- `Network/Packet.cs` - 클라이언트·서버 공용 패킷 정의

---

## 패킷 정의

공유되는 `Packet` 구조체(클래스)는 다음과 같습니다:

```csharp
public enum PacketType { 
    LobbyConnect = 1, 
    RoomList, 
    CreateRoom, 
    EnterRoom, 
    LeaveRoom, 
    ChatMessage 
}

public class Packet
{
    public PacketType Type { get; set; }
    public string Sender { get; set; }
    public string Data { get; set; }
    public List<string> RoomList { get; set; }

    public string ToJson() => JsonSerializer.Serialize(this);
    public static Packet FromJson(string json) => JsonSerializer.Deserialize<Packet>(json);
}
```

예시 JSON:

- 채팅 메시지: `{"Type":6,"Sender":"alice","Data":"Hello","RoomList":null}`
- 룸 목록: `{"Type":2,"Sender":null,"Data":null,"RoomList":["Room A","Room B"]}`

---

## 패킷 스펙(요약)

| 필드 | 타입 | 설명 |
|---|---:|---|
| `Type` | `PacketType` | 패킷 종류 식별자 (숫자 직렬화) |
| `Sender` | `string` | 발신자 닉네임(또는 null) |
| `Data` | `string` | 임의 문자열 페이로드 (메시지, 방 이름 등) |
| `RoomList` | `List<string>` | 룸 리스트 전송용(없으면 null) |

> 참고: 현재 열거형은 숫자값으로 직렬화됩니다. 사람이 읽기 쉬운 문자열(enum 이름)로 직렬화하려면 `JsonStringEnumConverter`를 적용하세요.

---

## 일반 시나리오 및 API 시퀀스

다음은 클라이언트가 서버에 접속하여 채팅방에 입장하고 메시지 주고받는 전형적인 흐름입니다.

1. 클라이언트 → 서버: `LobbyConnect` (Sender = 사용자명)
2. 서버 → 클라이언트: `RoomList` (현재 룸 목록)
3. 클라이언트 → 서버: `EnterRoom` (Data = 룸 이름) 또는 `CreateRoom`
4. 서버: 해당 룸에 사용자 추가, `ChatMessage`로 입장 안내 브로드캐스트
5. 클라이언트 → 서버: `ChatMessage` (Data = 메시지)
6. 서버 → 룸 내 모든 클라이언트: `ChatMessage` (브로드캐스트)
7. 클라이언트 → 서버: `LeaveRoom`
8. 서버 → 클라이언트: `RoomList` (갱신된 목록)

간단한 ASCII 시퀀스 다이어그램:

```
Client -> Server: LobbyConnect
Server -> Client: RoomList
Client -> Server: EnterRoom
Server -> Room: ChatMessage ("X님이 입장")
Client -> Server: ChatMessage
Server -> Room: ChatMessage (broadcast)
Client -> Server: LeaveRoom
Server -> Client: RoomList
```

---

## 서버 구성요소 (ChatServer)

- `Program.cs` - 포트(기본 5000)로 `TcpListener` 시작, 접속 수락 시 `ClientSession` 인스턴스 생성
- `ClientSession.cs` - 클라이언트별 수신 루프, 패킷 파싱 및 핸들링
- `Room.cs` - 룸의 사용자 목록 관리 및 브로드캐스트
- `RoomManager.cs` - 룸의 생성/조회 기능(싱글턴)

핵심 동작:
- `LobbyConnect` 수신 시 사용자명 저장 및 룸 목록 전송
- `CreateRoom`/`EnterRoom`은 `RoomManager`에서 룸을 생성하거나 가져와 입장 처리
- `ChatMessage`는 현재 룸의 모든 사용자에게 브로드캐스트
- 연결 종료 시 룸에서 자동으로 제거

---

## 클라이언트 동작 (ChatClient)

- UI: 사용자명 입력, 룸 목록, 채팅 로그, 메시지 입력
- 연결: `127.0.0.1:5000`로 `TcpClient` 연결
- 연결 시 `LobbyConnect` 전송
- 백그라운드 수신 루프에서 `Packet` 역직렬화 후 UI 갱신
- 메시지 전송 시 `ChatMessage` 패킷 전송

---

## 빌드 및 실행

요구사항:
- .NET 10 SDK (서버)
- Visual Studio (Windows Forms 클라이언트 빌드/실행)

빌드/실행 방법:
- 서버: `dotnet run --project ChatServer`
- 클라이언트: Visual Studio에서 `ChatClient` 프로젝트 실행

---

