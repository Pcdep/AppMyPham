using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gd_chính
{
    public partial class gdDiaChi : Form
    {
        public gdDiaChi()
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterScreen;
        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void gdDiaChi_Load(object sender, EventArgs e)
        {
            LoadUserInfo();
        }

        private void LoadUserInfo()
        {
            try
            {
                using (SqlConnection cn = Db.Open())
                {
                    // Lưu ý: Đảm bảo bảng Users đã có cột AddressText
                    string query = "SELECT FullName, Email, Phone, AddressText, AvatarPath FROM Users WHERE UserId = @uid";
                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@uid", Form1.CurrentUserId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                // Hiển thị lên phần trên
                                lblHienTen.Text = "Tên: " + reader["FullName"].ToString();
                                lblHienEmail.Text = "Email: " + reader["Email"].ToString();
                                lblHienSDT.Text = "SĐT: " + reader["Phone"].ToString();
                                lblHienDiaChi.Text = "Đ/c: " + reader["AddressText"].ToString();

                                // Điền sẵn vào ô nhập liệu bên dưới cho tiện sửa
                                txtNhapTen.Text = reader["FullName"].ToString();
                                // txtNhapEmail.Text = reader["Email"].ToString(); // Email tạm để trống như bạn yêu cầu
                                txtNhapSDT.Text = reader["Phone"].ToString();
                                txtNhapDiaChi.Text = reader["AddressText"].ToString();

                                string path = reader["AvatarPath"] != DBNull.Value ? reader["AvatarPath"].ToString() : "";

                                if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
                                {
                                    using (var stream = new System.IO.FileStream(path, System.IO.FileMode.Open, System.IO.FileAccess.Read))
                                    {
                                        picAvatar.Image = Image.FromStream(stream); // Gán vào picAvatar
                                    }
                                }
                                else
                                {
                                    // Nếu chưa có ảnh thì để hình mặc định (hoặc null)
                                    picAvatar.Image = null; // Hoặc gán hình cái máy ảnh vào đây
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex) { MessageBox.Show("Lỗi tải thông tin: " + ex.Message); }
        }

        private void btnXong_Click(object sender, EventArgs e)
        {
            string newName = txtNhapTen.Text.Trim();
            string newPhone = txtNhapSDT.Text.Trim();
            string newAddress = txtNhapDiaChi.Text.Trim();

            if (string.IsNullOrEmpty(newPhone) || string.IsNullOrEmpty(newAddress))
            {
                MessageBox.Show("Vui lòng nhập SĐT và Địa chỉ!");
                return;
            }

            try
            {
                using (SqlConnection cn = Db.Open())
                {
                    // Chỉ cập nhật Tên, SĐT, Địa chỉ (Email giữ nguyên chờ làm xác thực sau)
                    string query = @"UPDATE Users 
                                     SET FullName = @name, Phone = @phone, AddressText = @addr 
                                     WHERE UserId = @uid";

                    using (SqlCommand cmd = new SqlCommand(query, cn))
                    {
                        cmd.Parameters.AddWithValue("@name", newName);
                        cmd.Parameters.AddWithValue("@phone", newPhone);
                        cmd.Parameters.AddWithValue("@addr", newAddress);
                        cmd.Parameters.AddWithValue("@uid", Form1.CurrentUserId);

                        cmd.ExecuteNonQuery();

                        MessageBox.Show("Cập nhật thông tin thành công!");
                        this.Close(); // Đóng form để quay lại mua hàng
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi cập nhật: " + ex.Message);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            // Tìm Form1 cha
            Form1 main = Application.OpenForms["Form1"] as Form1;
            if (main != null)
            {
                // Mở lại giao diện Tài Khoản
                main.OpenChildForm(new gdTaiKhoan());

                // (Mẹo) Làm sáng lại nút menu Tài khoản bên trái cho đồng bộ
                main.SetActiveMenuButton(main.btnTaiKhoan);
            }
        }

        

        private void SaveAvatarToSQL(string path)
        {
            using (var cn = Db.Open())
            {
                // Nhớ chạy lệnh thêm cột AvatarPath trong SQL trước nhé!
                string query = "UPDATE Users SET AvatarPath = @path WHERE UserId = @uid";
                using (var cmd = new System.Data.SqlClient.SqlCommand(query, cn))
                {
                    cmd.Parameters.AddWithValue("@path", path);
                    cmd.Parameters.AddWithValue("@uid", Form1.CurrentUserId);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        private void picAvatar_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

            if (open.ShowDialog() == DialogResult.OK)
            {
                string sourceFile = open.FileName;

                // Tạo đường dẫn lưu file
                string folderPath = System.IO.Path.Combine(Application.StartupPath, "Avatars");
                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);

                string fileName = Guid.NewGuid().ToString() + System.IO.Path.GetExtension(sourceFile);
                string destPath = System.IO.Path.Combine(folderPath, fileName);

                try
                {
                    // Copy ảnh
                    System.IO.File.Copy(sourceFile, destPath, true);

                    // --- HIỆN ẢNH LÊN Guna2CirclePictureBox ---
                    // Nó sẽ tự cắt tròn vo cho bạn, không cần chỉnh gì thêm
                    picAvatar.Image = Image.FromFile(destPath);

                    // Lưu vào SQL
                    SaveAvatarToSQL(destPath);
                }
                catch (Exception ex) { MessageBox.Show("Lỗi: " + ex.Message); }
            }
        }
    }
}
