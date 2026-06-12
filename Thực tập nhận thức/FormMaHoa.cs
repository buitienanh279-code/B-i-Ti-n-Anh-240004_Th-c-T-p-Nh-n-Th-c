using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Thực_tập_nhận_thức
{
    public partial class FormMaHoa : Form
    {
        public string duongDanFile = "";


        public FormMaHoa()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnFile_Click(object sender, EventArgs e)
        {
            // Sử dụng try-catch để phần mềm không bị văng nếu có lỗi (Đúng chuẩn OOP)
            try
            {
                // 1. Khởi tạo công cụ chọn file
                OpenFileDialog openFileDialog = new OpenFileDialog();

                // 2. Ép cửa sổ mở đúng mục "This PC" (Sử dụng mã định danh hệ thống Windows)
                openFileDialog.InitialDirectory = "::{20D04FE0-3AEA-1069-A2D8-08002B30309D}";

                // 3. Thiết lập bộ lọc: Chỉ hiện file .txt để người dùng chọn đúng dữ liệu
                openFileDialog.Filter = "Text Files (*.txt)|*.txt";
                openFileDialog.Title = "Chọn file văn bản từ This PC";

                // 4. Hiển thị cửa sổ chọn file
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    duongDanFile += openFileDialog.FileName;
                    txtNoiDungFile.Text += openFileDialog.FileName;

                    // Thông báo nhỏ để người dùng biết đã xong
                    MessageBox.Show("Đã nạp file thành công!", "Thông báo");
                }
            }
            catch (Exception ex)
            {
                // Nếu có lỗi (file đang mở ở máy khác, không có quyền đọc...), hiện thông báo lỗi
                MessageBox.Show("Lỗi hệ thống: " + ex.Message, "Thông báo lỗi");
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Form1 f = new Form1();
            f.Show();
        }

        private void btnMaHoa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn file .txt hay chưa   
            if (string.IsNullOrEmpty(duongDanFile))
            {
                MessageBox.Show("Lỗi: Bạn chưa chọn file .txt đầu vào!", "Thông báo");
                return;
            }

            // 2. Kiểm tra xem người dùng đã nhập đủ 3 loại Key chưa
            if (string.IsNullOrWhiteSpace(txtCaesarKey.Text) ||
                string.IsNullOrWhiteSpace(txtRailKey.Text) ||
                string.IsNullOrWhiteSpace(txtBase64Key.Text))
            {
                MessageBox.Show("Lỗi: Vui lòng nhập đầy đủ 3 loại Key để mã hóa!", "Thông báo");
                return;
            }

            try
            {
                // Đọc nội dung file gốc ngầm
                string data = File.ReadAllText(duongDanFile);

                // 3. Thực hiện mã hóa qua 3 lớp liên tiếp
                string step1 = MaHoaCaesar(data, txtCaesarKey.Text);
                string step2 = MaHoaRailFence(step1, txtRailKey.Text);
                string finalResult = MaHoaBase64(step2, txtBase64Key.Text);

                try
                {
                    // Lệnh này giữ nguyên tên file, chỉ thay ruột bên trong bằng finalResult
                    System.IO.File.WriteAllText(duongDanFile, finalResult);

                    MessageBox.Show("Mã hóa thành công! File gốc đã được cập nhật nội dung mật.", "Thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi lưu file: " + ex.Message, "Lỗi");
                }

                // Lệnh này sẽ mở file cũ ra, xóa sạch chữ bên trong, và đổ chữ mới vào
                System.IO.File.WriteAllText(duongDanFile, finalResult);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình mã hóa: " + ex.Message);
            }
        }

        private string MaHoaCaesar(string input, string key)
        {
            // Thuật toán Caesar 
            // Kiểm tra xem Key nhập vào có phải là số không, nếu không thì bỏ qua mã hóa
            if (!int.TryParse(key, out int shift)) return input;

            shift = shift % 26; // Giới hạn bảng chữ cái 26 ký tự
            char[] buffer = input.ToCharArray();
            for (int i = 0; i < buffer.Length; i++)
            {

                char letter = buffer[i];
                if (char.IsLetter(letter))
                {
                    char d = char.IsUpper(letter) ? 'A' : 'a';
                    buffer[i] = (char)((((letter - d) + shift) % 26) + d);
                }
            }
            return new string(buffer);
        }

        private string MaHoaRailFence(string input, string key)

        {
            // Cần viết thuật toán Rail Fence vào đây
            if (!int.TryParse(key, out int rails) || rails <= 1) return input;
            if (String.IsNullOrEmpty(input)) return input;

            String[] rail = new string[rails];
            int curentRail = 0;
            bool directionDown = false;
            for (int i = 0; i < input.Length; i++)
            {
                rail[curentRail] += input[i];
                if (curentRail == 0 || curentRail == rails - 1)
                    directionDown = !directionDown;

                curentRail += directionDown ? 1 : -1;
            }
            return String.Join("", rail);
        }

        private string MaHoaBase64(string input, string key)
        {
            // Kiểm tra đầu vào rỗng
            if (string.IsNullOrEmpty(input)) return input;

            // Bước 1: Chuyển văn bản thành mảng các hạt nhị phân (8-bit)
            byte[] textBytes = System.Text.Encoding.UTF8.GetBytes(input);

            // Bước 2: Nhờ C# tự động cắt thành 6-bit và tra bảng giúp
            return Convert.ToBase64String(textBytes);
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnGiaiMa_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra đã chọn file .txt hay chưa   
            if (string.IsNullOrEmpty(duongDanFile))
            {
                MessageBox.Show("Lỗi: Bạn chưa chọn file .txt đầu vào!", "Thông báo");
                return;
            }

            // 2. Kiểm tra xem người dùng đã nhập đủ 3 loại Key chưa
            if (string.IsNullOrWhiteSpace(txtCaesarKey.Text) ||
                string.IsNullOrWhiteSpace(txtRailKey.Text) ||
                string.IsNullOrWhiteSpace(txtBase64Key.Text))
            {
                MessageBox.Show("Lỗi: Vui lòng nhập đầy đủ 3 loại Key để mã hóa!", "Thông báo");
                return;
            }

            // 2. Kiểm tra xem người dùng đã nhập đủ 3 loại Key chưa
            if (string.IsNullOrWhiteSpace(txtCaesarKey.Text) ||
                string.IsNullOrWhiteSpace(txtRailKey.Text) ||
                string.IsNullOrWhiteSpace(txtBase64Key.Text))
            {
                MessageBox.Show("Lỗi: Vui lòng nhập đầy đủ 3 loại Key để mã hóa!", "Thông báo");
                return;
            }

            try
            {
                // Đọc nội dung file gốc ngầm
                string data = File.ReadAllText(duongDanFile);

                // 1. Thực hiện giải mã qua 3 lớp ngược lại
                string step1 = GiaiMaBase64(data, txtBase64Key.Text);
                string step2 = GiaiMaRailFence(step1, txtRailKey.Text);
                string finalResult = GiaiMaCaesar(step2, txtCaesarKey.Text);

                try
                {
                    // Lệnh này giữ nguyên tên file, chỉ thay ruột bên trong bằng finalResult
                    System.IO.File.WriteAllText(duongDanFile, finalResult);

                    MessageBox.Show("Giải mã thành công! File gốc đã được cập nhật nội dung giải mã.", "Thành công");
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Có lỗi khi lưu file: " + ex.Message, "Lỗi");
                }

                // Lệnh này sẽ mở file cũ ra, xóa sạch chữ bên trong, và đổ chữ mới vào
                System.IO.File.WriteAllText(duongDanFile, finalResult);

            }
            catch (Exception ex)
            {
                MessageBox.Show("Có lỗi xảy ra trong quá trình giải mã: " + ex.Message);
            }

        }

        private string GiaiMaCaesar(string input, string key)
        {
            // Thuật toán giải mã Caesar (ngược lại với mã hóa)
            if (!int.TryParse(key, out int shift)) return input;
            shift = shift % 26; // Giới hạn bảng chữ cái 26 ký tự
            char[] buffer = input.ToCharArray();
            for (int i = 0; i < buffer.Length; i++)
            {
                char letter = buffer[i];
                if (char.IsLetter(letter))
                {
                    char d = char.IsUpper(letter) ? 'A' : 'a';
                    buffer[i] = (char)((((letter - d) - shift + 26) % 26) + d);
                }
            }
            return new string(buffer);
        }

        private string GiaiMaRailFence(string input, string key)
        {
            // Cần viết thuật toán giải mã Rail Fence vào đây
            if (!int.TryParse(key, out int rails) || rails <= 1) return input;
            if (String.IsNullOrEmpty(input)) return input;
            char[] decrypted = new char[input.Length];
            int index = 0;
            for (int r = 0; r < rails; r++)
            {
                int pos = r;
                bool down = true;
                while (pos < input.Length)
                {
                    decrypted[pos] = input[index++];
                    if (r == 0 || r == rails - 1)
                        pos += 2 * (rails - 1);
                    else
                        pos += down ? 2 * (rails - r - 1) : 2 * r;
                    down = !down;
                }
            }
            return new string(decrypted);
        }

        private string GiaiMaBase64(string input, string key)
        {
            // Kiểm tra đầu vào rỗng
            if (string.IsNullOrEmpty(input)) return input;
            try
            {
                // Bước 1: Chuyển chuỗi Base64 về mảng byte
                byte[] base64Bytes = Convert.FromBase64String(input);
                // Bước 2: Chuyển mảng byte về chuỗi văn bản gốc
                return System.Text.Encoding.UTF8.GetString(base64Bytes);
            }
            catch (FormatException)
            {
                MessageBox.Show("Lỗi: Dữ liệu không phải là chuỗi Base64 hợp lệ!", "Thông báo lỗi");
                return input; // Trả về nguyên bản nếu có lỗi
            }
        }
    }
}
    

