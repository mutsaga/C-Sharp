namespace ChatClient
{
    partial class MainForm
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        // 컨트롤 선언
        private System.Windows.Forms.TextBox txtUserName;
        private System.Windows.Forms.TextBox txtRoomName;
        private System.Windows.Forms.TextBox txtInput;
        private System.Windows.Forms.Button btnConnect;
        private System.Windows.Forms.Button btnEnterRoom;        
        private System.Windows.Forms.Button btnLeaveRoom;
        private System.Windows.Forms.Button btnSend;
        private System.Windows.Forms.ListBox lstRooms;
        private System.Windows.Forms.TextBox txtChatLog;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다. 
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.SuspendLayout();
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1087, 706);
            this.Name = "MainForm";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);

            this.txtUserName = new System.Windows.Forms.TextBox();
            this.txtRoomName = new System.Windows.Forms.TextBox();
            this.txtInput = new System.Windows.Forms.TextBox();
            this.btnConnect = new System.Windows.Forms.Button();
            this.btnEnterRoom = new System.Windows.Forms.Button();
            this.btnSend = new System.Windows.Forms.Button();
            this.lstRooms = new System.Windows.Forms.ListBox();
            this.txtChatLog = new System.Windows.Forms.TextBox();

            // 
            // txtUserName (이름 입력)
            // 
            this.txtUserName.Location = new System.Drawing.Point(12, 12);
            this.txtUserName.Size = new System.Drawing.Size(100, 21);
            this.txtUserName.Text = "유저명";

            // 
            // btnConnect (접속 버튼)
            // 
            this.btnConnect.Location = new System.Drawing.Point(118, 10);
            this.btnConnect.Size = new System.Drawing.Size(75, 23);
            this.btnConnect.Text = "로비 접속";
            this.btnConnect.Click += new System.EventHandler(this.btnConnect_Click);

            // 
            // txtRoomName (방 이름 입력)
            // 
            this.txtRoomName.Location = new System.Drawing.Point(250, 12);
            this.txtRoomName.Size = new System.Drawing.Size(100, 21);

            // 
            // btnEnterRoom (방 생성/입장 버튼)
            // 
            this.btnEnterRoom.Location = new System.Drawing.Point(356, 10);
            this.btnEnterRoom.Size = new System.Drawing.Size(100, 23);
            this.btnEnterRoom.Text = "방 생성/입장";
            this.btnEnterRoom.Click += new System.EventHandler(this.btnEnterRoom_Click);

            // 
            // btnLeaveRoom (방 퇴장 버튼)
            // 
            this.btnLeaveRoom = new System.Windows.Forms.Button();
            this.btnLeaveRoom.Location = new System.Drawing.Point(462, 10); // 입장 버튼 옆
            this.btnLeaveRoom.Size = new System.Drawing.Size(100, 23);
            this.btnLeaveRoom.Text = "방 퇴장";
            this.btnLeaveRoom.Click += new System.EventHandler(this.btnLeaveRoom_Click);

            // 
            // lstRooms (방 목록)
            // 
            this.lstRooms.Location = new System.Drawing.Point(12, 50);
            this.lstRooms.Size = new System.Drawing.Size(120, 300);

            // 
            // txtChatLog (채팅 로그창)
            // 
            this.txtChatLog.Location = new System.Drawing.Point(140, 50);
            this.txtChatLog.Multiline = true;
            this.txtChatLog.ReadOnly = true;
            this.txtChatLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtChatLog.Size = new System.Drawing.Size(430, 300);

            // 
            // txtInput (메시지 입력창)
            // 
            this.txtInput.Location = new System.Drawing.Point(140, 360);
            this.txtInput.Size = new System.Drawing.Size(350, 21);

            // 
            // btnSend (전송 버튼)
            // 
            this.btnSend.Location = new System.Drawing.Point(496, 358);
            this.btnSend.Size = new System.Drawing.Size(75, 25);
            this.btnSend.Text = "전송";
            this.btnSend.Click += new System.EventHandler(this.btnSend_Click);

            // MainForm 설정
            this.ClientSize = new System.Drawing.Size(584, 401);
            this.Controls.Add(this.txtUserName);
            this.Controls.Add(this.btnConnect);
            this.Controls.Add(this.txtRoomName);
            this.Controls.Add(this.btnEnterRoom);
            this.Controls.Add(this.btnLeaveRoom);
            this.Controls.Add(this.lstRooms);
            this.Controls.Add(this.txtChatLog);
            this.Controls.Add(this.txtInput);
            this.Controls.Add(this.btnSend);
            this.Text = "C# 멀티룸 채팅 클라이언트";

        }

        #endregion
    }
}

