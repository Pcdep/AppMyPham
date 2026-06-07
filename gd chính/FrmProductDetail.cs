using gd_chính;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

public partial class FrmProductDetail : Form
{
    
    private readonly ProductRepository _productRepo = new ProductRepository();
    private readonly CartRepository _cartRepo = new CartRepository();
    private int _currentProductId;

    private int _productId;
    private Label label5;
    private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
    private Label lblQty;
    private Label lblPrice;
    private Guna.UI2.WinForms.Guna2Button btn_MuaNgay;
    private Guna.UI2.WinForms.Guna2Button btnAddToCart;
    private Label lblRating;
    private Label txtDescription1;
    private Panel panelViewport2;
    private Guna.UI2.WinForms.Guna2TextBox txtDescription;
    private Label label13;
    private Label label11;
    private Guna.UI2.WinForms.Guna2Panel guna2Panel4;
    private Guna.UI2.WinForms.Guna2Panel guna2Panel3;
    private Guna.UI2.WinForms.Guna2Panel guna2Panel2;
    private Guna.UI2.WinForms.Guna2Panel guna2Panel1;
    private Label label7;
    private Panel panel2;
    private Krypton.Toolkit.KryptonPictureBox kryptonPictureBox1;
    private Guna.UI2.WinForms.Guna2PictureBox picProduct2;
    private Label label3;
    private Label lblName;
    private Guna.UI2.WinForms.Guna2PictureBox picProduct;
    private Panel panelContent;
    private Guna.UI2.WinForms.Guna2HtmlLabel lblOldPrice;
    private Guna.UI2.WinForms.Guna2TextBox txtDescription2;
    private FlowLayoutPanel flowBenefits;
    private Label lblSize;
    private Label label8;
    private Label label1;
    private Label label2;
    private Label label4;
    private PictureBox pictureBox5;
    private PictureBox pictureBox4;
    private PictureBox pictureBox3;
    private PictureBox pictureBox2;
    private PictureBox pictureBox1;
    private Guna.UI2.WinForms.Guna2CircleButton btnMinus;
    private Guna.UI2.WinForms.Guna2CircleButton btnPlus;
    private int _qty = 1;

    public FrmProductDetail()
    {
        InitializeComponent();

      
        btnAddToCart.Click += btnAddToCart_Click;
    }

    // Gọi hàm này mỗi lần muốn hiển thị sản phẩm khác
    public void LoadProduct(int productId)
    {
        _currentProductId = productId; // QUAN TRỌNG: lưu lại ID hiện tại
        _productId = productId;
        _qty = 1;
        UpdateQtyUI();

        var p = _productRepo.GetById(productId);
        if (p == null)
        {
            MessageBox.Show("Không tìm thấy sản phẩm trong DB.");
            return;
        }

        lblName.Text = p.Name;
        lblPrice.Text = string.Format("{0:N0}đ", p.Price);

        lblOldPrice.Text = p.OldPrice.HasValue
            ? string.Format("{0:N0}đ", p.OldPrice.Value)
            : "";

        lblSize.Text = string.IsNullOrWhiteSpace(p.Size) ? "" : p.Size;
        txtDescription.Text = p.Description ?? "";
        txtDescription2.Text = p.WarningText ?? "";


        picProduct.Image = LoadImageNoLock(p.ImagePath);
        picProduct2.Image = string.IsNullOrEmpty(p.ImagePath2) ? null : LoadImageNoLock(p.ImagePath2);
        RenderBenefits(p.Benefits);
        if (p.Rating.HasValue)
            lblRating.Text = p.Rating.Value.ToString("0.0") + "/10";
        else
            lblRating.Text = "";
    }
    private void RenderBenefits(List<string> benefits)
    {
        flowBenefits.Controls.Clear();
        if (benefits == null) return;

        foreach (var text in benefits)
        {
            var chip = new Guna.UI2.WinForms.Guna2Button();

            chip.Text = text;

            // LẤY ĐÚNG STYLE TỪ lblSize
            chip.Font = lblSize.Font;
            chip.ForeColor = lblSize.ForeColor;
            chip.DisabledState.ForeColor = chip.ForeColor;

            // Chip chỉ hiển thị
            chip.Enabled = false;

            // Layout chip
            chip.AutoRoundedCorners = true;
            chip.BorderRadius = 25;
            chip.Height = 60;
            chip.Width = 280;
            chip.FillColor = Color.FromArgb(238, 240, 245);
            chip.DisabledState.FillColor = Color.FromArgb(238, 240, 245);
            chip.Margin = new Padding(10, 8, 10, 8);

            // (Tuỳ chọn) căn chữ giống label
            chip.TextAlign = HorizontalAlignment.Center;

            flowBenefits.Controls.Add(chip);
        }
    }

    private void btnPlus_Click(object sender, EventArgs e)
    {
        _qty++; // Tăng lên 1 đơn vị
        UpdateQtyUI();
    }

    private void btnMinus_Click(object sender, EventArgs e)
    {
        if (_qty > 1) _qty--;
        UpdateQtyUI();
    }

    private void UpdateQtyUI()
    {
        lblQty.Text = _qty.ToString();
    }

    private void btnAddToCart_Click(object sender, EventArgs e)
    {
        int qty = _qty;     // hoặc biến qty bạn đang dùng
        int productId = _currentProductId;     // productId bạn đang load
        int userId = (Application.OpenForms["Form1"] as Form1)?.UserId ?? 1;

        _cartRepo.AddToCart(userId, productId, qty);

        // Báo Form1 refresh chấm đỏ + reload giỏ nếu đang mở
        var main = Application.OpenForms["Form1"] as Form1;
        main?.NotifyCartChanged();
        MessageBox.Show("Đã thêm vào giỏ hàng!");
    }

    // Load ảnh theo ImagePath (không lock file)
    private Image LoadImageNoLock(string path)
    {
        if (string.IsNullOrWhiteSpace(path)) return null;

        // Nếu path là tương đối: Images\abc.png
        string fullPath = Path.IsPathRooted(path)
            ? path
            : Path.Combine(Application.StartupPath, path);

        if (!File.Exists(fullPath)) return null;

        using (var fs = new FileStream(fullPath, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
        using (var img = Image.FromStream(fs))
        {
            return new Bitmap(img);
        }
    }

    private void InitializeComponent()
    {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmProductDetail));
            this.label5 = new System.Windows.Forms.Label();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblQty = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btn_MuaNgay = new Guna.UI2.WinForms.Guna2Button();
            this.btnAddToCart = new Guna.UI2.WinForms.Guna2Button();
            this.lblRating = new System.Windows.Forms.Label();
            this.txtDescription1 = new System.Windows.Forms.Label();
            this.panelViewport2 = new System.Windows.Forms.Panel();
            this.btnPlus = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btnMinus = new Guna.UI2.WinForms.Guna2CircleButton();
            this.pictureBox5 = new System.Windows.Forms.PictureBox();
            this.pictureBox4 = new System.Windows.Forms.PictureBox();
            this.pictureBox3 = new System.Windows.Forms.PictureBox();
            this.pictureBox2 = new System.Windows.Forms.PictureBox();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.flowBenefits = new System.Windows.Forms.FlowLayoutPanel();
            this.guna2Panel2 = new Guna.UI2.WinForms.Guna2Panel();
            this.label8 = new System.Windows.Forms.Label();
            this.guna2Panel1 = new Guna.UI2.WinForms.Guna2Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.guna2Panel3 = new Guna.UI2.WinForms.Guna2Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.guna2Panel4 = new Guna.UI2.WinForms.Guna2Panel();
            this.label4 = new System.Windows.Forms.Label();
            this.txtDescription2 = new Guna.UI2.WinForms.Guna2TextBox();
            this.lblOldPrice = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.txtDescription = new Guna.UI2.WinForms.Guna2TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.kryptonPictureBox1 = new Krypton.Toolkit.KryptonPictureBox();
            this.lblSize = new System.Windows.Forms.Label();
            this.picProduct2 = new Guna.UI2.WinForms.Guna2PictureBox();
            this.label3 = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.picProduct = new Guna.UI2.WinForms.Guna2PictureBox();
            this.panelContent = new System.Windows.Forms.Panel();
            this.guna2Panel5.SuspendLayout();
            this.panelViewport2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.flowBenefits.SuspendLayout();
            this.guna2Panel2.SuspendLayout();
            this.guna2Panel1.SuspendLayout();
            this.guna2Panel3.SuspendLayout();
            this.guna2Panel4.SuspendLayout();
            this.panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).BeginInit();
            this.panelContent.SuspendLayout();
            this.SuspendLayout();
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label5.Location = new System.Drawing.Point(530, 296);
            this.label5.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(137, 33);
            this.label5.TabIndex = 51;
            this.label5.Text = "Số lượng";
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel5.BorderColor = System.Drawing.Color.Black;
            this.guna2Panel5.BorderRadius = 30;
            this.guna2Panel5.BorderThickness = 2;
            this.guna2Panel5.Controls.Add(this.lblQty);
            this.guna2Panel5.Location = new System.Drawing.Point(768, 282);
            this.guna2Panel5.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(128, 62);
            this.guna2Panel5.TabIndex = 50;
            // 
            // lblQty
            // 
            this.lblQty.AutoSize = true;
            this.lblQty.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblQty.Location = new System.Drawing.Point(53, 16);
            this.lblQty.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblQty.Name = "lblQty";
            this.lblQty.Size = new System.Drawing.Size(26, 29);
            this.lblQty.TabIndex = 2;
            this.lblQty.Text = "1";
            this.lblQty.Click += new System.EventHandler(this.lblQty_Click);
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.Red;
            this.lblPrice.Location = new System.Drawing.Point(493, 209);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(276, 55);
            this.lblPrice.TabIndex = 46;
            this.lblPrice.Text = "1.000.000₫";
            // 
            // btn_MuaNgay
            // 
            this.btn_MuaNgay.Animated = true;
            this.btn_MuaNgay.BackColor = System.Drawing.Color.Transparent;
            this.btn_MuaNgay.BorderRadius = 25;
            this.btn_MuaNgay.CustomImages.HoveredImage = ((System.Drawing.Image)(resources.GetObject("resource.HoveredImage")));
            this.btn_MuaNgay.CustomImages.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.btn_MuaNgay.CustomImages.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_MuaNgay.CustomImages.ImageOffset = new System.Drawing.Point(10, -2);
            this.btn_MuaNgay.CustomImages.ImageSize = new System.Drawing.Size(50, 50);
            this.btn_MuaNgay.DisabledState.BorderColor = System.Drawing.Color.Gray;
            this.btn_MuaNgay.DisabledState.CustomBorderColor = System.Drawing.Color.Gray;
            this.btn_MuaNgay.DisabledState.FillColor = System.Drawing.Color.DarkGray;
            this.btn_MuaNgay.DisabledState.ForeColor = System.Drawing.Color.Transparent;
            this.btn_MuaNgay.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(208)))), ((int)(((byte)(142)))));
            this.btn_MuaNgay.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btn_MuaNgay.ForeColor = System.Drawing.Color.White;
            this.btn_MuaNgay.HoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_MuaNgay.HoverState.ForeColor = System.Drawing.Color.White;
            this.btn_MuaNgay.Location = new System.Drawing.Point(498, 366);
            this.btn_MuaNgay.Name = "btn_MuaNgay";
            this.btn_MuaNgay.Size = new System.Drawing.Size(251, 75);
            this.btn_MuaNgay.TabIndex = 25;
            this.btn_MuaNgay.Text = "Mua ngay";
            this.btn_MuaNgay.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btn_MuaNgay.TextOffset = new System.Drawing.Point(70, -2);
            this.btn_MuaNgay.UseTransparentBackground = true;
            this.btn_MuaNgay.Click += new System.EventHandler(this.btn_MuaNgay_Click);
            // 
            // btnAddToCart
            // 
            this.btnAddToCart.Animated = true;
            this.btnAddToCart.BackColor = System.Drawing.Color.Transparent;
            this.btnAddToCart.BorderRadius = 25;
            this.btnAddToCart.CustomImages.HoveredImage = ((System.Drawing.Image)(resources.GetObject("resource.HoveredImage1")));
            this.btnAddToCart.CustomImages.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.btnAddToCart.CustomImages.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAddToCart.CustomImages.ImageOffset = new System.Drawing.Point(10, -2);
            this.btnAddToCart.CustomImages.ImageSize = new System.Drawing.Size(50, 50);
            this.btnAddToCart.DisabledState.BorderColor = System.Drawing.Color.Gray;
            this.btnAddToCart.DisabledState.CustomBorderColor = System.Drawing.Color.Gray;
            this.btnAddToCart.DisabledState.FillColor = System.Drawing.Color.DarkGray;
            this.btnAddToCart.DisabledState.ForeColor = System.Drawing.Color.Transparent;
            this.btnAddToCart.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(218)))), ((int)(((byte)(112)))));
            this.btnAddToCart.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnAddToCart.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.HoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAddToCart.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnAddToCart.Location = new System.Drawing.Point(794, 366);
            this.btnAddToCart.Name = "btnAddToCart";
            this.btnAddToCart.Size = new System.Drawing.Size(381, 75);
            this.btnAddToCart.TabIndex = 24;
            this.btnAddToCart.Text = "Thêm vào giỏ hàng";
            this.btnAddToCart.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnAddToCart.TextOffset = new System.Drawing.Point(70, -2);
            this.btnAddToCart.UseTransparentBackground = true;
            this.btnAddToCart.Click += new System.EventHandler(this.btnAddToCart_Click_1);
            // 
            // lblRating
            // 
            this.lblRating.AutoSize = true;
            this.lblRating.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRating.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.lblRating.Location = new System.Drawing.Point(363, 693);
            this.lblRating.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblRating.Name = "lblRating";
            this.lblRating.Size = new System.Drawing.Size(73, 42);
            this.lblRating.TabIndex = 23;
            this.lblRating.Text = "9.4";
            // 
            // txtDescription1
            // 
            this.txtDescription1.AutoSize = true;
            this.txtDescription1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription1.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.txtDescription1.Location = new System.Drawing.Point(30, 1123);
            this.txtDescription1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.txtDescription1.Name = "txtDescription1";
            this.txtDescription1.Size = new System.Drawing.Size(0, 31);
            this.txtDescription1.TabIndex = 17;
            // 
            // panelViewport2
            // 
            this.panelViewport2.BackColor = System.Drawing.Color.White;
            this.panelViewport2.Controls.Add(this.btnPlus);
            this.panelViewport2.Controls.Add(this.btnMinus);
            this.panelViewport2.Controls.Add(this.pictureBox5);
            this.panelViewport2.Controls.Add(this.pictureBox4);
            this.panelViewport2.Controls.Add(this.pictureBox3);
            this.panelViewport2.Controls.Add(this.pictureBox2);
            this.panelViewport2.Controls.Add(this.pictureBox1);
            this.panelViewport2.Controls.Add(this.flowBenefits);
            this.panelViewport2.Controls.Add(this.txtDescription2);
            this.panelViewport2.Controls.Add(this.lblOldPrice);
            this.panelViewport2.Controls.Add(this.txtDescription);
            this.panelViewport2.Controls.Add(this.label5);
            this.panelViewport2.Controls.Add(this.guna2Panel5);
            this.panelViewport2.Controls.Add(this.lblPrice);
            this.panelViewport2.Controls.Add(this.btn_MuaNgay);
            this.panelViewport2.Controls.Add(this.btnAddToCart);
            this.panelViewport2.Controls.Add(this.lblRating);
            this.panelViewport2.Controls.Add(this.txtDescription1);
            this.panelViewport2.Controls.Add(this.label13);
            this.panelViewport2.Controls.Add(this.label11);
            this.panelViewport2.Controls.Add(this.label7);
            this.panelViewport2.Controls.Add(this.panel2);
            this.panelViewport2.Controls.Add(this.picProduct2);
            this.panelViewport2.Controls.Add(this.label3);
            this.panelViewport2.Controls.Add(this.lblName);
            this.panelViewport2.Controls.Add(this.picProduct);
            this.panelViewport2.Location = new System.Drawing.Point(0, 7);
            this.panelViewport2.Margin = new System.Windows.Forms.Padding(2);
            this.panelViewport2.Name = "panelViewport2";
            this.panelViewport2.Size = new System.Drawing.Size(1245, 1343);
            this.panelViewport2.TabIndex = 27;
            this.panelViewport2.Paint += new System.Windows.Forms.PaintEventHandler(this.panelViewport2_Paint);
            // 
            // btnPlus
            // 
            this.btnPlus.BorderThickness = 2;
            this.btnPlus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnPlus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnPlus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnPlus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnPlus.FillColor = System.Drawing.Color.Transparent;
            this.btnPlus.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPlus.ForeColor = System.Drawing.Color.Black;
            this.btnPlus.Location = new System.Drawing.Point(901, 282);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnPlus.Size = new System.Drawing.Size(62, 62);
            this.btnPlus.TabIndex = 64;
            this.btnPlus.Text = "+";
            this.btnPlus.TextOffset = new System.Drawing.Point(3, -5);
            this.btnPlus.Click += new System.EventHandler(this.btnPlus_Click);
            // 
            // btnMinus
            // 
            this.btnMinus.BorderThickness = 2;
            this.btnMinus.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.btnMinus.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.btnMinus.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.btnMinus.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.btnMinus.FillColor = System.Drawing.Color.Transparent;
            this.btnMinus.Font = new System.Drawing.Font("Segoe UI", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMinus.ForeColor = System.Drawing.Color.Black;
            this.btnMinus.Location = new System.Drawing.Point(701, 282);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnMinus.Size = new System.Drawing.Size(62, 62);
            this.btnMinus.TabIndex = 63;
            this.btnMinus.Text = "-";
            this.btnMinus.TextOffset = new System.Drawing.Point(3, -4);
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            // 
            // pictureBox5
            // 
            this.pictureBox5.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox5.Image")));
            this.pictureBox5.Location = new System.Drawing.Point(581, 737);
            this.pictureBox5.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox5.Name = "pictureBox5";
            this.pictureBox5.Size = new System.Drawing.Size(49, 55);
            this.pictureBox5.TabIndex = 62;
            this.pictureBox5.TabStop = false;
            // 
            // pictureBox4
            // 
            this.pictureBox4.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox4.Image")));
            this.pictureBox4.Location = new System.Drawing.Point(526, 737);
            this.pictureBox4.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox4.Name = "pictureBox4";
            this.pictureBox4.Size = new System.Drawing.Size(49, 55);
            this.pictureBox4.TabIndex = 61;
            this.pictureBox4.TabStop = false;
            // 
            // pictureBox3
            // 
            this.pictureBox3.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox3.Image")));
            this.pictureBox3.Location = new System.Drawing.Point(472, 737);
            this.pictureBox3.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox3.Name = "pictureBox3";
            this.pictureBox3.Size = new System.Drawing.Size(49, 55);
            this.pictureBox3.TabIndex = 60;
            this.pictureBox3.TabStop = false;
            // 
            // pictureBox2
            // 
            this.pictureBox2.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox2.Image")));
            this.pictureBox2.Location = new System.Drawing.Point(416, 737);
            this.pictureBox2.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox2.Name = "pictureBox2";
            this.pictureBox2.Size = new System.Drawing.Size(49, 55);
            this.pictureBox2.TabIndex = 59;
            this.pictureBox2.TabStop = false;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("pictureBox1.Image")));
            this.pictureBox1.Location = new System.Drawing.Point(362, 737);
            this.pictureBox1.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(49, 55);
            this.pictureBox1.TabIndex = 58;
            this.pictureBox1.TabStop = false;
            // 
            // flowBenefits
            // 
            this.flowBenefits.Controls.Add(this.guna2Panel2);
            this.flowBenefits.Controls.Add(this.guna2Panel1);
            this.flowBenefits.Controls.Add(this.guna2Panel3);
            this.flowBenefits.Controls.Add(this.guna2Panel4);
            this.flowBenefits.Location = new System.Drawing.Point(348, 530);
            this.flowBenefits.Name = "flowBenefits";
            this.flowBenefits.Size = new System.Drawing.Size(666, 151);
            this.flowBenefits.TabIndex = 57;
            this.flowBenefits.Paint += new System.Windows.Forms.PaintEventHandler(this.flowBenefits_Paint);
            // 
            // guna2Panel2
            // 
            this.guna2Panel2.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel2.BorderRadius = 25;
            this.guna2Panel2.BorderThickness = 1;
            this.guna2Panel2.Controls.Add(this.label8);
            this.guna2Panel2.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.guna2Panel2.ForeColor = System.Drawing.Color.White;
            this.guna2Panel2.Location = new System.Drawing.Point(2, 2);
            this.guna2Panel2.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel2.Name = "guna2Panel2";
            this.guna2Panel2.Size = new System.Drawing.Size(151, 65);
            this.guna2Panel2.TabIndex = 12;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.BackColor = System.Drawing.Color.Transparent;
            this.label8.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label8.Location = new System.Drawing.Point(14, 17);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(123, 31);
            this.label8.TabIndex = 11;
            this.label8.Text = "Dọn dẹp";
            // 
            // guna2Panel1
            // 
            this.guna2Panel1.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel1.BorderRadius = 25;
            this.guna2Panel1.BorderThickness = 1;
            this.guna2Panel1.Controls.Add(this.label1);
            this.guna2Panel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.guna2Panel1.ForeColor = System.Drawing.Color.White;
            this.guna2Panel1.Location = new System.Drawing.Point(157, 2);
            this.guna2Panel1.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel1.Name = "guna2Panel1";
            this.guna2Panel1.Size = new System.Drawing.Size(339, 65);
            this.guna2Panel1.TabIndex = 11;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.BackColor = System.Drawing.Color.Transparent;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label1.Location = new System.Drawing.Point(108, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 31);
            this.label1.TabIndex = 11;
            this.label1.Text = "Dọn dẹp";
            // 
            // guna2Panel3
            // 
            this.guna2Panel3.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel3.BorderRadius = 25;
            this.guna2Panel3.BorderThickness = 1;
            this.guna2Panel3.Controls.Add(this.label2);
            this.guna2Panel3.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.guna2Panel3.ForeColor = System.Drawing.Color.White;
            this.guna2Panel3.Location = new System.Drawing.Point(500, 2);
            this.guna2Panel3.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel3.Name = "guna2Panel3";
            this.guna2Panel3.Size = new System.Drawing.Size(163, 65);
            this.guna2Panel3.TabIndex = 13;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.BackColor = System.Drawing.Color.Transparent;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label2.Location = new System.Drawing.Point(20, 17);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(123, 31);
            this.label2.TabIndex = 11;
            this.label2.Text = "Dọn dẹp";
            // 
            // guna2Panel4
            // 
            this.guna2Panel4.BorderColor = System.Drawing.Color.Transparent;
            this.guna2Panel4.BorderRadius = 25;
            this.guna2Panel4.BorderThickness = 1;
            this.guna2Panel4.Controls.Add(this.label4);
            this.guna2Panel4.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(238)))), ((int)(((byte)(240)))), ((int)(((byte)(245)))));
            this.guna2Panel4.ForeColor = System.Drawing.Color.White;
            this.guna2Panel4.Location = new System.Drawing.Point(2, 71);
            this.guna2Panel4.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel4.Name = "guna2Panel4";
            this.guna2Panel4.Size = new System.Drawing.Size(275, 65);
            this.guna2Panel4.TabIndex = 12;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.BackColor = System.Drawing.Color.Transparent;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label4.Location = new System.Drawing.Point(76, 17);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(123, 31);
            this.label4.TabIndex = 11;
            this.label4.Text = "Dọn dẹp";
            // 
            // txtDescription2
            // 
            this.txtDescription2.BorderThickness = 0;
            this.txtDescription2.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription2.DefaultText = "";
            this.txtDescription2.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDescription2.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDescription2.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription2.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription2.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription2.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription2.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.txtDescription2.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription2.Location = new System.Drawing.Point(24, 1131);
            this.txtDescription2.Margin = new System.Windows.Forms.Padding(6);
            this.txtDescription2.Multiline = true;
            this.txtDescription2.Name = "txtDescription2";
            this.txtDescription2.PlaceholderText = "";
            this.txtDescription2.ReadOnly = true;
            this.txtDescription2.SelectedText = "";
            this.txtDescription2.Size = new System.Drawing.Size(1175, 180);
            this.txtDescription2.TabIndex = 56;
            // 
            // lblOldPrice
            // 
            this.lblOldPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblOldPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblOldPrice.ForeColor = System.Drawing.SystemColors.ControlDark;
            this.lblOldPrice.Location = new System.Drawing.Point(765, 222);
            this.lblOldPrice.Name = "lblOldPrice";
            this.lblOldPrice.Size = new System.Drawing.Size(101, 31);
            this.lblOldPrice.TabIndex = 55;
            this.lblOldPrice.Text = "2̶5̶0̶.̶0̶0̶0̶₫̶";
            // 
            // txtDescription
            // 
            this.txtDescription.BorderThickness = 0;
            this.txtDescription.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.txtDescription.DefaultText = "";
            this.txtDescription.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.txtDescription.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.txtDescription.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.txtDescription.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtDescription.ForeColor = System.Drawing.SystemColors.ControlDarkDark;
            this.txtDescription.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.txtDescription.Location = new System.Drawing.Point(24, 857);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(6);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.PlaceholderText = "";
            this.txtDescription.ReadOnly = true;
            this.txtDescription.SelectedText = "";
            this.txtDescription.Size = new System.Drawing.Size(1175, 212);
            this.txtDescription.TabIndex = 53;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label13.Location = new System.Drawing.Point(41, 1083);
            this.label13.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(144, 29);
            this.label13.TabIndex = 16;
            this.label13.Text = "CẢNH BÁO";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label11.Location = new System.Drawing.Point(29, 807);
            this.label11.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(308, 42);
            this.label11.TabIndex = 14;
            this.label11.Text = "TÌM HIỂU THÊM";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label7.Location = new System.Drawing.Point(349, 474);
            this.label7.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(310, 42);
            this.label7.TabIndex = 10;
            this.label7.Text = "NHỮNG LỢI ÍCH";
            // 
            // panel2
            // 
            this.panel2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panel2.Controls.Add(this.kryptonPictureBox1);
            this.panel2.Controls.Add(this.lblSize);
            this.panel2.Location = new System.Drawing.Point(601, 129);
            this.panel2.Margin = new System.Windows.Forms.Padding(2);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(148, 62);
            this.panel2.TabIndex = 7;
            // 
            // kryptonPictureBox1
            // 
            this.kryptonPictureBox1.Image = ((System.Drawing.Image)(resources.GetObject("kryptonPictureBox1.Image")));
            this.kryptonPictureBox1.Location = new System.Drawing.Point(5, 6);
            this.kryptonPictureBox1.Margin = new System.Windows.Forms.Padding(2);
            this.kryptonPictureBox1.Name = "kryptonPictureBox1";
            this.kryptonPictureBox1.Size = new System.Drawing.Size(48, 48);
            this.kryptonPictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.AutoSize;
            this.kryptonPictureBox1.TabIndex = 8;
            this.kryptonPictureBox1.TabStop = false;
            // 
            // lblSize
            // 
            this.lblSize.AutoSize = true;
            this.lblSize.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSize.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(98)))), ((int)(((byte)(245)))));
            this.lblSize.Location = new System.Drawing.Point(59, 18);
            this.lblSize.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblSize.Name = "lblSize";
            this.lblSize.Size = new System.Drawing.Size(57, 25);
            this.lblSize.TabIndex = 5;
            this.lblSize.Text = "0ML";
            // 
            // picProduct2
            // 
            this.picProduct2.BorderRadius = 20;
            this.picProduct2.ImageRotate = 0F;
            this.picProduct2.Location = new System.Drawing.Point(24, 474);
            this.picProduct2.Margin = new System.Windows.Forms.Padding(2);
            this.picProduct2.Name = "picProduct2";
            this.picProduct2.Size = new System.Drawing.Size(297, 306);
            this.picProduct2.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picProduct2.TabIndex = 6;
            this.picProduct2.TabStop = false;
            this.picProduct2.Click += new System.EventHandler(this.picProduct2_Click);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.label3.Location = new System.Drawing.Point(498, 145);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(99, 29);
            this.label3.TabIndex = 4;
            this.label3.Text = "Kích cỡ";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.lblName.Location = new System.Drawing.Point(491, 25);
            this.lblName.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(279, 42);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "Tên Sản Phẩm";
            // 
            // picProduct
            // 
            this.picProduct.BorderRadius = 20;
            this.picProduct.ImageRotate = 0F;
            this.picProduct.Location = new System.Drawing.Point(24, 25);
            this.picProduct.Margin = new System.Windows.Forms.Padding(2);
            this.picProduct.Name = "picProduct";
            this.picProduct.Size = new System.Drawing.Size(413, 416);
            this.picProduct.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picProduct.TabIndex = 1;
            this.picProduct.TabStop = false;
            // 
            // panelContent
            // 
            this.panelContent.AutoScroll = true;
            this.panelContent.Controls.Add(this.panelViewport2);
            this.panelContent.Location = new System.Drawing.Point(0, -5);
            this.panelContent.Margin = new System.Windows.Forms.Padding(2);
            this.panelContent.Name = "panelContent";
            this.panelContent.Size = new System.Drawing.Size(1281, 1036);
            this.panelContent.TabIndex = 3;
            // 
            // FrmProductDetail
            // 
            this.ClientSize = new System.Drawing.Size(1283, 1034);
            this.Controls.Add(this.panelContent);
            this.Name = "FrmProductDetail";
            this.Load += new System.EventHandler(this.FrmProductDetail_Load);
            this.guna2Panel5.ResumeLayout(false);
            this.guna2Panel5.PerformLayout();
            this.panelViewport2.ResumeLayout(false);
            this.panelViewport2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox5)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox4)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox3)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.flowBenefits.ResumeLayout(false);
            this.guna2Panel2.ResumeLayout(false);
            this.guna2Panel2.PerformLayout();
            this.guna2Panel1.ResumeLayout(false);
            this.guna2Panel1.PerformLayout();
            this.guna2Panel3.ResumeLayout(false);
            this.guna2Panel3.PerformLayout();
            this.guna2Panel4.ResumeLayout(false);
            this.guna2Panel4.PerformLayout();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.kryptonPictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProduct)).EndInit();
            this.panelContent.ResumeLayout(false);
            this.ResumeLayout(false);

    }

    private void btnAddToCart_Click_1(object sender, EventArgs e)
    {

    }

    private void panelViewport2_Paint(object sender, PaintEventArgs e)
    {

    }

    private void flowBenefits_Paint(object sender, PaintEventArgs e)
    {

    }

    private void FrmProductDetail_Load(object sender, EventArgs e)
    {

    }

    private void btn_MuaNgay_Click(object sender, EventArgs e)
    {
        // 1. Lấy User đang đăng nhập (như logic cũ của bạn)
        int userId = (Application.OpenForms["Form1"] as Form1)?.UserId ?? 1;

        // 2. Lấy số lượng khách đang chọn trên màn hình
        // Lưu ý: Biến _qty là biến toàn cục bạn đã khai báo trong FrmProductDetail
        int qtyToBuy = _qty;

        // 3. Khởi tạo form Mua Hàng
        var frmBuyNow = new gdMuaHang();

        // 4. Mở form con (dùng hàm OpenChildForm của Form1 để nó lọt vào Panel)
        var main = Application.OpenForms["Form1"] as Form1;
        if (main != null)
        {
            main.OpenChildForm(frmBuyNow); // Hàm này bạn đã có bên Form1
        }
        else
        {
            frmBuyNow.Show(); // Fallback nếu chạy lẻ
        }

        // 5. Truyền dữ liệu sang để hiển thị
        // _currentProductId: là ID sản phẩm đang xem
        frmBuyNow.LoadBuyNow(userId, _currentProductId, qtyToBuy);
    }

    private void lblQty_Click(object sender, EventArgs e)
    {

    }

    private void picProduct2_Click(object sender, EventArgs e)
    {

    }
}
