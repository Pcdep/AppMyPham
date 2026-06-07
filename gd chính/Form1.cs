using gd_chính.Models;
using Guna.UI2.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gd_chính
{
    public partial class Form1 : Form
    {
        private int _dir = 1;                 // 1: đi tới, -1: đi lui
        private int _normalPauseMs = 2500;    // dừng giữa các slide
        private int _endPauseMs = 4500;       // dừng lâu hơn ở 2 đầu (0 và last)

        private readonly List<Image> _slides = new List<Image>();
        private int _currentIndex = 0;

        private int _targetLeft = 0;
        private int _speedPxPerTick = 15;   // tốc độ trượt (px/tick). 30-60 là đẹp
        private bool _isAnimating = false;
        private TimeSpan _timeRemaining;
        private gdUuDai _frmUuDai;
        private gdHotDeals _frmHotDeals;
        private gdThongBao _frmThongBao;
        private gdHoTro _frmHoTro;
        public static int CurrentUserId = 0;
        private readonly ProductRepository _productRepo = new ProductRepository();




        ////////////////////////////////////////////////////////////////////////////////// TEST GIỎ HÀNG

        private int _qty = 1;        // số lượng đang chọn
        private int _cartCount = 0;  // số lượng trong giỏ

        // ====== BADGE ======
        private Guna2CircleButton _badge;
        private readonly Timer _badgeAnimTimer = new Timer { Interval = 15 };
        private readonly float[] _bounce = { 1f, 1.35f, 0.95f, 1.15f, 1f };
        private int _bounceIndex = 0;

        private int _badgeBaseSize = 18;
        private Point _badgeCenter;


        ////////////////////////////////////////////////////////////////////// TEST siderbar

        private readonly Dictionary<Type, Form> _cache = new Dictionary<Type, Form>();
        private Form _currentPage;


        private Control _homeView;      // ví dụ: flowLayoutPanelContent
        private Panel _containerPanel;  // ví dụ: panelViewport2

        //////////////////////////////////////////////////////////////////////
        private Guna2CircleButton _cartDot;





        public Form1()
        {
            InitializeComponent();

            this.StartPosition = FormStartPosition.CenterScreen;
            // Giảm flicker cho Form
            this.DoubleBuffered = true;

            EnableDoubleBuffer(panelImage);
            EnableDoubleBuffer(flowLayoutPanelContent);

            LoadSlides();
            BuildSlides();

            // Timer tự chuyển
            timerAuto.Interval = _normalPauseMs;
            timerAuto.Tick += (_, __) => AutoStep();
            timerAuto.Start();

            // Timer animation
            timerAnim.Tick += (_, __) => AnimateTick();

            // Resize để banner luôn fit đúng kích thước
            this.Resize += (_, __) => RebuildOnResize();





            // 1) Gán đúng 2 biến này theo tên control của bạn
            _containerPanel = panelViewport2;          // vùng nội dung bên phải
            _homeView = flowLayoutPanelContent;        // “trang chính” của bạn (đổi đúng tên)

            // mặc định đang ở Home
            ShowHome();
        }

        ////////////////////////////////////////////////////////////////////////////////// TEST GIỎ HÀNG

        public int UserId => CurrentUserId;
        private readonly CartRepository _cartRepo = new CartRepository();
        private gdGioiHang _frmCart;             // form giỏ hàng của bạn (đổi đúng tên)

        private void SetupCartDot()
        {
            _cartDot = new Guna2CircleButton
            {
                Size = new Size(10, 10),
                FillColor = Color.FromArgb(255, 77, 79), // đỏ
                Visible = false,

                // để không bị click/ focus
                Enabled = false,
                TabStop = false,

                BackColor = Color.Transparent,
                UseTransparentBackground = true,
                ShadowDecoration = { Enabled = false },
            };

            // QUAN TRỌNG: fix màu xám khi Disabled
            _cartDot.DisabledState.FillColor = _cartDot.FillColor;
            _cartDot.DisabledState.BorderColor = _cartDot.FillColor;
            _cartDot.DisabledState.CustomBorderColor = _cartDot.FillColor;

            _cartDot.Parent = btnCart;
            _cartDot.BringToFront();
            _cartDot.Location = new Point(btnCart.Width - 12, 2);

            btnCart.SizeChanged += (s, e) =>
                _cartDot.Location = new Point(btnCart.Width - 12, 2);
        }


        public void SetActiveMenuButton(Guna2Button activeButton)
        {
            // 1. Tắt đèn tất cả các nút trước (đưa về trạng thái thường)
            btnKhamPha.Checked = false;
            btnGioHang.Checked = false;
            // btnUuDai.Checked = false; // Thêm các nút khác nếu có
            // btnHotDeals.Checked = false;

            // 2. Bật đèn nút được chọn
            if (activeButton != null)
            {
                activeButton.Checked = true;
            }
        }

        //////////////////////////////////////////////////////////////////////////



        private Form GetOrCreatePage<T>() where T : Form, new()
        {
            Form page;
            if (_cache.TryGetValue(typeof(T), out page) && page != null && !page.IsDisposed)
                return page;

            page = new T();
            page.TopLevel = false;
            page.FormBorderStyle = FormBorderStyle.None;
            page.Dock = DockStyle.Fill;

            _containerPanel.Controls.Add(page);
            _cache[typeof(T)] = page;
            return page;
        }

        public void OpenPage<T>() where T : Form, new()
        {
            // Ẩn Home
            _homeView.Visible = false;

            // Ẩn trang hiện tại (KHÔNG Close)
            if (_currentPage != null) _currentPage.Hide();

            var page = GetOrCreatePage<T>();
            _currentPage = page;

            page.Show();
            page.BringToFront();
        }

        public void ShowHome()
        {
            // Ẩn form con đang mở
            if (_currentPage != null) _currentPage.Hide();

            // Hiện lại Home
            _homeView.Visible = true;
            _homeView.BringToFront();
        }

        ////////////////////////////////////////////////////////////////////////////////// TEST GIỎ HÀNG


        private void SetupCartButtonNoShrink()
        {
            // đảm bảo hover/pressed không đổi size ảnh
            btnCart.HoverState.ImageSize = btnCart.ImageSize;
            btnCart.PressedState.ImageSize = btnCart.ImageSize;

            // đảm bảo hover/pressed không đổi offset
            btnCart.HoverState.ImageOffset = btnCart.ImageOffset;
            btnCart.PressedState.ImageOffset = btnCart.ImageOffset;
        }






        public void NotifyCartChanged()
        {
            RefreshCartDot();

            // nếu form giỏ hàng đang mở thì reload ngay
            if (_frmCart != null && !_frmCart.IsDisposed)
                _frmCart.ReloadCartAsync(CurrentUserId);
        }

        public void RefreshCartDot()
        {
            bool hasItems = _cartRepo.HasItems(CurrentUserId);
            if (_cartDot != null) _cartDot.Visible = hasItems;
        }



        ////////////////////////////////////////////////////////////////////////

        private Form _activeChild;
        private FrmProductDetail _frmProductDetail;

        private void ProductCard_Click(object sender, EventArgs e)
        {
            Control c = sender as Control;
            if (c == null || c.Tag == null) return;

            int productId;
            if (!int.TryParse(c.Tag.ToString(), out productId)) return;

            if (_frmProductDetail == null || _frmProductDetail.IsDisposed)
                _frmProductDetail = new FrmProductDetail();

            _frmProductDetail.LoadProduct(productId);
            OpenChildForm(_frmProductDetail);

        }




        public void OpenChildForm(Form child)
        {
            // Ẩn form con đang mở (không Close để khỏi mất dữ liệu)
            if (_activeChild != null && !_activeChild.IsDisposed)
                _activeChild.Hide();

            _activeChild = child;

            child.TopLevel = false;
            child.FormBorderStyle = FormBorderStyle.None;
            child.Dock = DockStyle.Fill;

            // Nếu chưa add vào panel thì add
            if (!panelViewport2.Controls.Contains(child))
                panelViewport2.Controls.Add(child);

            child.BringToFront();
            child.Show();
        }

        ////////////////////////////////////////////////////////////////////////
        private void WireProductCard(Control card, int productId)
        {
            // Gán Tag cho chính card
            card.Tag = productId;
            card.Click += ProductCard_Click;


            // Gán Tag + Click cho tất cả control con trong card
            foreach (Control child in card.Controls)
            {
                child.Tag = productId;
                child.Click += ProductCard_Click;

            }
        }
        ////////////////////////////////////////////////////////////////////////




        private void AutoStep()
        {
            if (_slides.Count < 2 || _isAnimating) return;

            int next = _currentIndex + _dir;

            // Nếu sắp vượt quá biên -> đảo hướng (ping-pong)
            if (next >= _slides.Count)
            {
                _dir = -1;
                next = _currentIndex + _dir;
            }
            else if (next < 0)
            {
                _dir = 1;
                next = _currentIndex + _dir;
            }

            StartAnimateToIndex(next);
        }

        private void LoadSlides()
        {
            // CÁCH 1 (khuyến nghị): Add ảnh vào Resources rồi dùng:
            // _slides.Add(Properties.Resources.poster1);
            // _slides.Add(Properties.Resources.poster2);
            string pathFolder = Application.StartupPath + @"\Images\";
            // CÁCH 2: Load từ file nhưng copy để không lock file
            _slides.Add(LoadImageNoLock(pathFolder + "Poster3.jpg"));
            _slides.Add(LoadImageNoLock(pathFolder + "Poster1.jpg"));
            _slides.Add(LoadImageNoLock(pathFolder + "Poster2.jpg"));
            _slides.Add(LoadImageNoLock(pathFolder + "Poster4.jpg"));
        }

        private Image LoadImageNoLock(string path)
        {
            using (var temp = Image.FromFile(path))
            {
                return new Bitmap(temp);
            }
        }

        private void BuildSlides()
        {
            panelContent.Controls.Clear();

            int w = panelViewport.ClientSize.Width;
            int h = panelViewport.ClientSize.Height;

            if (w <= 0 || h <= 0 || _slides.Count == 0) return;

            for (int i = 0; i < _slides.Count; i++)
            {
                var pb = new PictureBox
                {
                    Image = _slides[i],
                    SizeMode = PictureBoxSizeMode.Zoom,     // giống banner (giữ tỉ lệ)
                    Location = new Point(i * w, 0),
                    Size = new Size(w, h),
                    Cursor = Cursors.Hand
                };

                // (tuỳ chọn) click vào banner
                pb.Click += (_, __) => MessageBox.Show($"Clicked slide {i + 1}");

                panelContent.Controls.Add(pb);
            }

            panelContent.Size = new Size(_slides.Count * w, h);
            panelContent.Left = -_currentIndex * w;
            panelContent.Top = 0;
        }



        private void StartAnimateToIndex(int index)
        {
            timerAuto.Stop(); // quan trọng: stop để nhịp dừng tính sau khi trượt xong

            int w = panelViewport.ClientSize.Width;
            _currentIndex = index;
            _targetLeft = -index * w;

            _isAnimating = true;
            timerAnim.Start();
        }

        private void AnimateTick()
        {
            int currentLeft = panelContent.Left;
            int delta = _targetLeft - currentLeft;

            if (Math.Abs(delta) <= _speedPxPerTick)
            {
                panelContent.Left = _targetLeft;
                timerAnim.Stop();
                _isAnimating = false;

                // Nhịp dừng: ở 2 đầu dừng lâu hơn
                bool atEnd = (_currentIndex == 0 || _currentIndex == _slides.Count - 1);
                timerAuto.Interval = atEnd ? _endPauseMs : _normalPauseMs;
                timerAuto.Start();

                return;
            }

            panelContent.Left += Math.Sign(delta) * _speedPxPerTick;
        }

        // ===== 4) RESIZE =====
        private void RebuildOnResize()
        {
            // giữ đúng slide đang đứng khi resize
            BuildSlides();
        }

        // ===== 5) giảm flicker cho Panel =====
        private void EnableDoubleBuffer(Control ctl)
        {
            var prop = typeof(Control).GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
            prop?.SetValue(ctl, true, null);
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (var img in _slides) img.Dispose();
            base.OnFormClosed(e);
        }


        private void guna2PictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void guna2Button4_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void guna2TextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox2_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox3_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {

            _timeRemaining = TimeSpan.FromHours(2);
            timerFlashSale.Start();

            btnKhamPha.Checked = true;

            SetupCartButtonNoShrink();
            SetupCartDot();
            RefreshCartDot();

            WireProductCard(ProductCard1, 1);
            WireProductCard(ProductCard2, 2);
            WireProductCard(ProductCard3, 3);
            WireProductCard(ProductCard4, 4);
            WireProductCard(ProductCard5, 5);
            
            UpdateTimeUI();
            
        }
        private void Form1_Shown(object sender, EventArgs e)
        {
            this.WindowState = FormWindowState.Normal; // Đảm bảo không bị thu nhỏ
            this.Activate();       // Kích hoạt form
            this.TopMost = true;   // Ép lên trên cùng
            this.TopMost = false;  // Trả lại trạng thái bình thường ngay lập tức
            this.Focus();          // Lấy tiêu điểm bàn phím
                                   // 2. --- THÊM ĐOẠN NÀY ĐỂ CĂN GIỮA TUYỆT ĐỐI ---
                                   // Cách này tính toán lại vị trí dựa trên màn hình chính xác tại thời điểm hiện tại
            int x = (Screen.PrimaryScreen.WorkingArea.Width - this.Width) / 2;
            int y = (Screen.PrimaryScreen.WorkingArea.Height - this.Height) / 2;
            this.Location = new Point(x, y);
        }

        private void guna2PictureBox2_Click_2(object sender, EventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2GradientTileButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click(object sender, EventArgs e)
        {

        }

        private void guna2ImageRadioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void guna2Button2_Click(object sender, EventArgs e)
        {

        }

        private void panelViewport_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panelContent_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2PictureBox4_Click(object sender, EventArgs e)
        {

        }

        private void guna2PictureBox5_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void guna2GradientPanel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void rjButton3_Click(object sender, EventArgs e)
        {

        }

        private void rjButton1_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox1_Click_1(object sender, EventArgs e)
        {

        }

        private void flpProducts_Paint(object sender, PaintEventArgs e)
        {

        }

        private void guna2VScrollBar1_Scroll(object sender, ScrollEventArgs e)
        {

        }

        private void panelImage_Paint(object sender, PaintEventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click_1(object sender, EventArgs e)
        {

        }

        private void guna2ImageButton1_Click_1(object sender, EventArgs e)
        {

        }









        //////////////////////////////////////////////////////////////////////////////////TEST TIMER


        private void timerFlashSale_Tick(object sender, EventArgs e)
        {
            // Trừ đi 1 giây
            _timeRemaining = _timeRemaining.Subtract(TimeSpan.FromSeconds(1));

            // Kiểm tra nếu hết giờ
            if (_timeRemaining.TotalSeconds <= 0)
            {
                timerFlashSale.Stop();
                _timeRemaining = TimeSpan.Zero; // Giữ ở số 00:00:00

                // Hành động khi hết giờ (Ví dụ: Ẩn nút mua, hiện thông báo)
                // btnMuaNgay.Enabled = false;
                // MessageBox.Show("Đã kết thúc Flash Sale!");
            }

            // Cập nhật lên màn hình
            UpdateTimeUI();
        }

        // Hàm vẽ số ra Label
        private void UpdateTimeUI()
        {
            // ToString("00") để đảm bảo số 5 sẽ hiện là "05"
            lblGio.Text = _timeRemaining.Hours.ToString("00");
            lblPhut.Text = _timeRemaining.Minutes.ToString("00");
            lblGiay.Text = _timeRemaining.Seconds.ToString("00");

            // Nếu thời gian đếm ngược > 24h, bạn có thể cộng ngày vào giờ
            // lblGio.Text = ((int)_timeRemaining.TotalHours).ToString("00");
        }
    


        //////////////////////////////////////////////////////////////////////////////////





        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label19_Click(object sender, EventArgs e)
        {

        }

        private void lblQty_Click(object sender, EventArgs e)
        {

        }

        private void btnKhamPha_Click(object sender, EventArgs e)
        {
            ShowHome();
        }

        private void btnCart_Click(object sender, EventArgs e)
        {
            btnGioHang_Click(sender, e);
        }

        public void btnGioHang_Click(object sender, EventArgs e)
        {
            if (CurrentUserId == 0)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem giỏ hàng!");
                gdDangNhap frmLogin = new gdDangNhap();
                frmLogin.Show();
                this.Hide();
                return;
            }
            // --------------------------------------

            if (_frmCart == null || _frmCart.IsDisposed)
            {
                _frmCart = new gdGioiHang();
            }

            OpenChildForm(_frmCart);

            // Truyền CurrentUserId vào
            _frmCart.ReloadCartAsync(CurrentUserId);

            SetActiveMenuButton(btnGioHang);
        }

        private void panelSidebar_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnUuDai_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu form chưa tạo hoặc đã bị tắt thì tạo mới
            if (_frmUuDai == null || _frmUuDai.IsDisposed)
            {
                _frmUuDai = new gdUuDai();
            }

            // 2. Mở form lên Panel chính
            OpenChildForm(_frmUuDai);

            // 3. Làm sáng nút menu "Ưu Đãi"
            SetActiveMenuButton(btnUuDai);
        }

        private void guna2GradientPanel11_Paint(object sender, PaintEventArgs e)
        {

        }

        public void btnTaiKhoan_Click(object sender, EventArgs e)
        {
            if (CurrentUserId == 0)
            {
                gdDangNhap frmLogin = new gdDangNhap();
                frmLogin.Show();
                this.Hide();
            }
            else
            {
                // Nếu đã đăng nhập -> Mở form Tài khoản của tôi
                gdTaiKhoan frmAccount = new gdTaiKhoan();
                OpenChildForm(frmAccount);

                // Làm sáng nút menu Tài khoản
                SetActiveMenuButton(btnTaiKhoan);
            }
        }

        public void btnGiaoHang_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra: Chưa đăng nhập -> Bắt đăng nhập ngay
            if (CurrentUserId == 0)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem đơn hàng!");
                gdDangNhap frmLogin = new gdDangNhap();
                frmLogin.Show();
                this.Hide();
                return;
            }

            // 2. Nếu đã đăng nhập -> Mở giao diện Đơn hàng (gdDonHang)
            gdDonHang frmOrders = new gdDonHang();

            // Mở form này lọt vào Panel chính (thay thế form hiện tại)
            OpenChildForm(frmOrders);

            // 3. Làm sáng nút menu "Giao Hàng"
            SetActiveMenuButton(btnGiaoHang);
        }

        private void btnHotDeals_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu form chưa tạo hoặc đã bị tắt thì tạo mới
            if (_frmHotDeals == null || _frmHotDeals.IsDisposed)
            {
                _frmHotDeals = new gdHotDeals();
            }

            // 2. Mở form lên Panel chính
            OpenChildForm(_frmHotDeals);

            // 3. Làm sáng nút menu "Hot Deals"
            SetActiveMenuButton(btnHotDeals);
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            // 1. Bắt buộc đăng nhập mới được xem thông báo
            if (CurrentUserId == 0)
            {
                MessageBox.Show("Vui lòng đăng nhập để xem thông báo!");
                gdDangNhap frmLogin = new gdDangNhap();
                frmLogin.Show();
                this.Hide();
                return;
            }

            // 2. Kiểm tra nếu form chưa tạo hoặc đã bị tắt thì tạo mới
            if (_frmThongBao == null || _frmThongBao.IsDisposed)
            {
                _frmThongBao = new gdThongBao();
            }

            // 3. Mở form lên Panel chính
            OpenChildForm(_frmThongBao);

            // 4. Làm sáng nút menu "Thông Báo"
            SetActiveMenuButton(btnThongBao);
        }

        private void btnHoTro_Click(object sender, EventArgs e)
        {
            // 1. Kiểm tra nếu form chưa tạo hoặc đã bị tắt thì tạo mới
            if (_frmHoTro == null || _frmHoTro.IsDisposed)
            {
                _frmHoTro = new gdHoTro();
            }

            // 2. Mở form lên Panel chính
            OpenChildForm(_frmHoTro);

            // 3. Làm sáng nút menu "Hỗ Trợ"
            SetActiveMenuButton(btnHoTro);
        }

        private void guna2TextBox1_TextChanged_1(object sender, EventArgs e)
        {
            string keyword = guna2TextBox1.Text.Trim();

            // 1. Nếu ô trống hoặc quá ngắn -> Ẩn danh sách đi
            if (keyword.Length < 1)
            {
                flpSearchResults.Controls.Clear();
                flpSearchResults.Visible = false;
                flpSearchResults.Height = 0;
                return;
            }

            // 2. Gọi hàm tìm kiếm
            List<Product> results = _productRepo.SearchProducts(keyword);

            // 3. Nếu không có kết quả -> Cũng ẩn đi
            if (results.Count == 0)
            {
                flpSearchResults.Visible = false;
                return;
            }

            // 4. Có kết quả -> Hiển thị
            flpSearchResults.SuspendLayout(); // Tạm ngưng vẽ để đỡ giật
            flpSearchResults.Controls.Clear();

            foreach (var p in results)
            {
                SearchItem item = new SearchItem();
                item.SetData(p.ProductId, p.Name, p.Price, p.ImagePath);

                // Chỉnh kích thước item bằng chiều rộng khay chứa
                item.Width = flpSearchResults.ClientSize.Width - 20;
                item.Margin = new Padding(0, 0, 0, 0);

                // Gắn sự kiện: Bấm vào dòng gợi ý thì mở chi tiết sản phẩm
                item.Click += (s, ev) =>
                {
                    // Gọi hàm mở chi tiết (bạn đã có sẵn hàm này trong Form1)
                    OpenProductDetail(p.ProductId);

                    // Ẩn khung tìm kiếm sau khi chọn
                    flpSearchResults.Visible = false;
                    guna2TextBox1.Clear();
                };

                // Gắn sự kiện click cho cả các control con bên trong SearchItem (để bấm đâu cũng ăn)
                foreach (Control c in item.Controls)
                {
                    c.Click += (s, ev) =>
                    {
                        OpenProductDetail(p.ProductId);
                        flpSearchResults.Visible = false;
                        guna2TextBox1.Clear();
                    };
                }

                flpSearchResults.Controls.Add(item);
            }

            // 5. Tự động chỉnh chiều cao của khay chứa cho vừa khít số lượng kết quả
            // Giả sử mỗi item cao 60px
            int itemHeight = 60;
            flpSearchResults.Height = results.Count * itemHeight + 5; // +5 cho dư ra chút

            flpSearchResults.Visible = true;
            flpSearchResults.BringToFront(); // Đảm bảo nó nổi lên trên
            flpSearchResults.ResumeLayout();
        }

        // Hàm hỗ trợ mở chi tiết (dùng lại code cũ của bạn)
        private void OpenProductDetail(int productId)
        {
            if (_frmProductDetail == null || _frmProductDetail.IsDisposed)
                _frmProductDetail = new FrmProductDetail();

            _frmProductDetail.LoadProduct(productId);
            OpenChildForm(_frmProductDetail);
        }
    }
    }

