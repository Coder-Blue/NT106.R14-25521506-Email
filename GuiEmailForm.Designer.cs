namespace NT106.R14_25521506_Email
{
    partial class GuiEmailForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblNguoiGui = new Label();
            txtNguoiGui = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblNguoiNhan = new Label();
            txtNguoiNhan = new TextBox();
            lblTieuDeThu = new Label();
            txtTieuDe = new TextBox();
            lblNoiDung = new Label();
            txtNoiDung = new TextBox();
            lblTepDinhKem = new Label();
            txtTepDinhKem = new TextBox();
            btnChonTep = new Button();
            btnGui = new Button();
            lblTrangThai = new Label();
            SuspendLayout();
            // 
            // lblTieuDe
            // 
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(24, 16);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(251, 30);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "Gửi Email qua Gmail";
            // 
            // lblNguoiGui
            // 
            lblNguoiGui.AutoSize = true;
            lblNguoiGui.Font = new Font("Segoe UI", 10F);
            lblNguoiGui.Location = new Point(24, 64);
            lblNguoiGui.Name = "lblNguoiGui";
            lblNguoiGui.Size = new Size(76, 19);
            lblNguoiGui.TabIndex = 1;
            lblNguoiGui.Text = "Người gửi:";
            // 
            // txtNguoiGui
            // 
            txtNguoiGui.Font = new Font("Segoe UI", 10F);
            txtNguoiGui.Location = new Point(130, 61);
            txtNguoiGui.Name = "txtNguoiGui";
            txtNguoiGui.PlaceholderText = "example@gmail.com";
            txtNguoiGui.Size = new Size(260, 25);
            txtNguoiGui.TabIndex = 2;
            // 
            // lblMatKhau
            // 
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 10F);
            lblMatKhau.Location = new Point(410, 64);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(120, 19);
            lblMatKhau.TabIndex = 3;
            lblMatKhau.Text = "Mật khẩu ứng dụng:";
            // 
            // txtMatKhau
            // 
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(548, 61);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.PlaceholderText = "16 ký tự app password";
            txtMatKhau.Size = new Size(230, 25);
            txtMatKhau.TabIndex = 4;
            txtMatKhau.UseSystemPasswordChar = true;
            // 
            // lblNguoiNhan
            // 
            lblNguoiNhan.AutoSize = true;
            lblNguoiNhan.Font = new Font("Segoe UI", 10F);
            lblNguoiNhan.Location = new Point(24, 104);
            lblNguoiNhan.Name = "lblNguoiNhan";
            lblNguoiNhan.Size = new Size(88, 19);
            lblNguoiNhan.TabIndex = 5;
            lblNguoiNhan.Text = "Người nhận:";
            // 
            // txtNguoiNhan
            // 
            txtNguoiNhan.Font = new Font("Segoe UI", 10F);
            txtNguoiNhan.Location = new Point(130, 101);
            txtNguoiNhan.Name = "txtNguoiNhan";
            txtNguoiNhan.PlaceholderText = "nguoinhan@gmail.com";
            txtNguoiNhan.Size = new Size(648, 25);
            txtNguoiNhan.TabIndex = 6;
            // 
            // lblTieuDeThu
            // 
            lblTieuDeThu.AutoSize = true;
            lblTieuDeThu.Font = new Font("Segoe UI", 10F);
            lblTieuDeThu.Location = new Point(24, 144);
            lblTieuDeThu.Name = "lblTieuDeThu";
            lblTieuDeThu.Size = new Size(61, 19);
            lblTieuDeThu.TabIndex = 7;
            lblTieuDeThu.Text = "Tiêu đề:";
            // 
            // txtTieuDe
            // 
            txtTieuDe.Font = new Font("Segoe UI", 10F);
            txtTieuDe.Location = new Point(130, 141);
            txtTieuDe.Name = "txtTieuDe";
            txtTieuDe.Size = new Size(648, 25);
            txtTieuDe.TabIndex = 8;
            // 
            // lblNoiDung
            // 
            lblNoiDung.AutoSize = true;
            lblNoiDung.Font = new Font("Segoe UI", 10F);
            lblNoiDung.Location = new Point(24, 184);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(69, 19);
            lblNoiDung.TabIndex = 9;
            lblNoiDung.Text = "Nội dung:";
            // 
            // txtNoiDung
            // 
            txtNoiDung.Font = new Font("Segoe UI", 10F);
            txtNoiDung.Location = new Point(130, 181);
            txtNoiDung.Multiline = true;
            txtNoiDung.Name = "txtNoiDung";
            txtNoiDung.ScrollBars = ScrollBars.Vertical;
            txtNoiDung.Size = new Size(648, 180);
            txtNoiDung.TabIndex = 10;
            // 
            // lblTepDinhKem
            // 
            lblTepDinhKem.AutoSize = true;
            lblTepDinhKem.Font = new Font("Segoe UI", 10F);
            lblTepDinhKem.Location = new Point(24, 384);
            lblTepDinhKem.Name = "lblTepDinhKem";
            lblTepDinhKem.Size = new Size(89, 19);
            lblTepDinhKem.TabIndex = 11;
            lblTepDinhKem.Text = "Tệp đính kèm:";
            // 
            // txtTepDinhKem
            // 
            txtTepDinhKem.Font = new Font("Segoe UI", 10F);
            txtTepDinhKem.Location = new Point(130, 381);
            txtTepDinhKem.Name = "txtTepDinhKem";
            txtTepDinhKem.ReadOnly = true;
            txtTepDinhKem.Size = new Size(530, 25);
            txtTepDinhKem.TabIndex = 12;
            // 
            // btnChonTep
            // 
            btnChonTep.Font = new Font("Segoe UI", 10F);
            btnChonTep.Location = new Point(672, 379);
            btnChonTep.Name = "btnChonTep";
            btnChonTep.Size = new Size(106, 29);
            btnChonTep.TabIndex = 13;
            btnChonTep.Text = "Chọn tệp...";
            btnChonTep.UseVisualStyleBackColor = true;
            btnChonTep.Click += btnChonTep_Click;
            // 
            // btnGui
            // 
            btnGui.BackColor = Color.FromArgb(51, 122, 183);
            btnGui.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            btnGui.ForeColor = Color.White;
            btnGui.Location = new Point(130, 430);
            btnGui.Name = "btnGui";
            btnGui.Size = new Size(140, 40);
            btnGui.TabIndex = 14;
            btnGui.Text = "Gửi Email";
            btnGui.UseVisualStyleBackColor = false;
            btnGui.Click += btnGui_Click;
            // 
            // lblTrangThai
            // 
            lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
            lblTrangThai.Location = new Point(290, 440);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(488, 24);
            lblTrangThai.TabIndex = 15;
            lblTrangThai.Text = "Chưa gửi.";
            // 
            // GuiEmailForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(804, 490);
            Controls.Add(lblTrangThai);
            Controls.Add(btnGui);
            Controls.Add(btnChonTep);
            Controls.Add(txtTepDinhKem);
            Controls.Add(lblTepDinhKem);
            Controls.Add(txtNoiDung);
            Controls.Add(lblNoiDung);
            Controls.Add(txtTieuDe);
            Controls.Add(lblTieuDeThu);
            Controls.Add(txtNguoiNhan);
            Controls.Add(lblNguoiNhan);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtNguoiGui);
            Controls.Add(lblNguoiGui);
            Controls.Add(lblTieuDe);
            Name = "GuiEmailForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "NT106.R14 - Gửi Email";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblNguoiGui;
        private TextBox txtNguoiGui;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblNguoiNhan;
        private TextBox txtNguoiNhan;
        private Label lblTieuDeThu;
        private TextBox txtTieuDe;
        private Label lblNoiDung;
        private TextBox txtNoiDung;
        private Label lblTepDinhKem;
        private TextBox txtTepDinhKem;
        private Button btnChonTep;
        private Button btnGui;
        private Label lblTrangThai;
    }
}
