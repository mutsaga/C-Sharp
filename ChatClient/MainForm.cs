using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChatClient
{
    public partial class MainForm : Form
    {
        private TcpClient _client;
        private NetworkStream _stream;
        private bool _isConnected = false;

        public MainForm()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        // 서버 접속 및 수신 루프 시작
        private async void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                _client = new TcpClient("127.0.0.1", 5000);
                _stream = _client.GetStream();
                _isConnected = true;

                // 로비 접속 패킷 전송
                SendPacket(new Packet { Type = PacketType.LobbyConnect, Sender = txtUserName.Text });

                _ = ReceiveLoop(); // 비동기 수신 시작
                MessageBox.Show("서버 연결 성공!");
            }
            catch (Exception ex) { MessageBox.Show($"연결 에러: {ex.Message}"); }
        }

        // 패킷 수신 루프 (멀티스레드)
        private async Task ReceiveLoop()
        {
            byte[] buffer = new byte[4096];
            try
            {
                while (_isConnected)
                {
                    int n = await _stream.ReadAsync(buffer, 0, buffer.Length);
                    if (n == 0) break;

                    string json = Encoding.UTF8.GetString(buffer, 0, n);
                    var packet = JsonSerializer.Deserialize<Packet>(json);

                    // UI 스레드에서 컨트롤 업데이트
                    this.Invoke(new MethodInvoker(() => HandlePacket(packet)));
                }
            }
            catch { _isConnected = false; }
        }

        // 패킷 타입별 처리
        private void HandlePacket(Packet packet)
        {
            switch (packet.Type)
            {
                case PacketType.RoomList:
                    lstRooms.Items.Clear();
                    packet.RoomList?.ForEach(r => lstRooms.Items.Add(r));
                    break;
                case PacketType.ChatMessage:
                    txtChatLog.AppendText($"[{packet.Sender ?? "System"}] {packet.Data}{Environment.NewLine}");
                    txtChatLog.ScrollToCaret(); // 스크롤 하단 유지
                    break;
            }
        }

        // 방 입장 버튼
        private void btnEnterRoom_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtRoomName.Text)) return;
            SendPacket(new Packet { Type = PacketType.EnterRoom, Data = txtRoomName.Text });
            txtChatLog.Clear();
            txtChatLog.AppendText($"--- {txtRoomName.Text} 방에 입장했습니다 ---{Environment.NewLine}");
        }

        // 방 퇴장 버튼 클릭 이벤트
        private void btnLeaveRoom_Click(object sender, EventArgs e)
        {
            if (_stream == null) return;

            // 1. 서버에 퇴장 패킷 전송
            SendPacket(new Packet
            {
                Type = PacketType.LeaveRoom,
                Sender = txtUserName.Text
            });

            // 2. 클라이언트 UI 초기화
            txtChatLog.AppendText($"--- 방에서 퇴장하였습니다 ---{Environment.NewLine}");
            txtRoomName.Clear();

            // 필요 시 채팅 로그를 비우거나 로비 안내 메시지 출력
            // txtChatLog.Clear(); 
        }

        // 메시지 전송
        private void btnSend_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtInput.Text)) return;

            SendPacket(new Packet
            {
                Type = PacketType.ChatMessage,
                Sender = txtUserName.Text,
                Data = txtInput.Text
            });
            txtInput.Clear();
        }

        // 패킷 전송 공통 로직
        private void SendPacket(Packet packet)
        {
            if (_stream == null) return;
            string json = JsonSerializer.Serialize(packet);
            byte[] buffer = Encoding.UTF8.GetBytes(json);
            _stream.Write(buffer, 0, buffer.Length);
        }
    }
}
