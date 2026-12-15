using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using MimeKit;

namespace NT106.R14_25521506_Email
{
    public partial class GuiEmailForm : Form
    {
        public GuiEmailForm()
        {
            InitializeComponent();
        }

        private void btnChonTep_Click(object sender, EventArgs e)
        {
            OpenFileDialog hopThoai = new OpenFileDialog();
            hopThoai.Title = "Chọn tệp đính kèm";
            if (hopThoai.ShowDialog() == DialogResult.OK)
            {
                txtTepDinhKem.Text = hopThoai.FileName;
            }
        }

        private async void btnGui_Click(object sender, EventArgs e)
        {
            string nguoiGui = txtNguoiGui.Text.Trim();
            string matKhau = txtMatKhau.Text.Replace(" ", "");
            string nguoiNhan = txtNguoiNhan.Text.Trim();
            string tieuDe = txtTieuDe.Text.Trim();
            string noiDung = txtNoiDung.Text;
            string tep = txtTepDinhKem.Text.Trim();

            if (nguoiGui == "" || matKhau == "" || nguoiNhan == "" || tieuDe == "")
            {
                MessageBox.Show("Nhập đủ người gửi, mật khẩu ứng dụng, người nhận và tiêu đề nha.", "Thiếu thông tin");
                return;
            }

            if (tep != "" && !File.Exists(tep))
            {
                MessageBox.Show("Không tìm thấy tệp đính kèm.", "Lỗi");
                return;
            }

            // Tạo thư bằng MimeKit, phần này tự mã hoá tiêu đề tiếng Việt với tệp đính kèm
            MimeMessage thu = new MimeMessage();
            thu.From.Add(new MailboxAddress("", nguoiGui));
            thu.To.Add(new MailboxAddress("", nguoiNhan));
            thu.Subject = tieuDe;

            BodyBuilder than = new BodyBuilder();
            than.TextBody = noiDung;
            if (tep != "")
            {
                than.Attachments.Add(tep);
            }
            thu.Body = than.ToMessageBody();

            btnGui.Enabled = false;
            lblTrangThai.Text = "Đang kết nối tới smtp.gmail.com...";

            using (SmtpClient may = new SmtpClient())
            {
                try
                {
                    await may.ConnectAsync("smtp.gmail.com", 587, SecureSocketOptions.StartTls);
                    lblTrangThai.Text = "Đang đăng nhập...";
                    await may.AuthenticateAsync(nguoiGui, matKhau);

                    lblTrangThai.Text = "Đang gửi thư...";
                    await may.SendAsync(thu);
                    await may.DisconnectAsync(true);

                    lblTrangThai.Text = "Đã gửi lúc " + DateTime.Now.ToString("HH:mm:ss");
                    MessageBox.Show("Gửi email thành công!", "Thông báo");
                }
                catch (Exception ex)
                {
                    lblTrangThai.Text = "Gửi thất bại.";
                    MessageBox.Show("Không gửi được email: " + ex.Message, "Lỗi");
                }
            }

            btnGui.Enabled = true;
        }
    }
}
