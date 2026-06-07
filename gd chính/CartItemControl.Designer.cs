namespace gd_chính
{
    partial class CartItemControl
    {
        /// <summary> 
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CartItemControl));
            this.lblName = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.btnPlus = new Guna.UI2.WinForms.Guna2CircleButton();
            this.btnMinus = new Guna.UI2.WinForms.Guna2CircleButton();
            this.guna2Panel5 = new Guna.UI2.WinForms.Guna2Panel();
            this.lblQty = new System.Windows.Forms.Label();
            this.pic = new Guna.UI2.WinForms.Guna2PictureBox();
            this.btnRemove = new Guna.UI2.WinForms.Guna2Button();
            this.guna2CustomGradientPanel1 = new Guna.UI2.WinForms.Guna2CustomGradientPanel();
            this.btnMua = new Guna.UI2.WinForms.Guna2Button();
            this.guna2Panel5.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).BeginInit();
            this.guna2CustomGradientPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(5)))), ((int)(((byte)(52)))), ((int)(((byte)(161)))));
            this.lblName.Location = new System.Drawing.Point(332, 31);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(220, 33);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Tên Sản Phẩm";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.BackColor = System.Drawing.Color.Transparent;
            this.lblPrice.Font = new System.Drawing.Font("Microsoft Sans Serif", 13.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPrice.ForeColor = System.Drawing.Color.Red;
            this.lblPrice.Location = new System.Drawing.Point(711, 149);
            this.lblPrice.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(183, 42);
            this.lblPrice.TabIndex = 47;
            this.lblPrice.Text = "125.000₫";
            this.lblPrice.Click += new System.EventHandler(this.lblPrice_Click);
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
            this.btnPlus.Location = new System.Drawing.Point(1141, 139);
            this.btnPlus.Name = "btnPlus";
            this.btnPlus.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnPlus.Size = new System.Drawing.Size(62, 62);
            this.btnPlus.TabIndex = 67;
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
            this.btnMinus.Location = new System.Drawing.Point(941, 139);
            this.btnMinus.Name = "btnMinus";
            this.btnMinus.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.btnMinus.Size = new System.Drawing.Size(62, 62);
            this.btnMinus.TabIndex = 66;
            this.btnMinus.Text = "-";
            this.btnMinus.TextOffset = new System.Drawing.Point(3, -4);
            this.btnMinus.Click += new System.EventHandler(this.btnMinus_Click);
            // 
            // guna2Panel5
            // 
            this.guna2Panel5.BackColor = System.Drawing.Color.Transparent;
            this.guna2Panel5.BorderColor = System.Drawing.Color.Black;
            this.guna2Panel5.BorderRadius = 30;
            this.guna2Panel5.BorderThickness = 2;
            this.guna2Panel5.Controls.Add(this.lblQty);
            this.guna2Panel5.Location = new System.Drawing.Point(1008, 139);
            this.guna2Panel5.Margin = new System.Windows.Forms.Padding(2);
            this.guna2Panel5.Name = "guna2Panel5";
            this.guna2Panel5.Size = new System.Drawing.Size(128, 62);
            this.guna2Panel5.TabIndex = 65;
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
            // 
            // pic
            // 
            this.pic.BorderRadius = 20;
            this.pic.ImageRotate = 0F;
            this.pic.Location = new System.Drawing.Point(95, 13);
            this.pic.Margin = new System.Windows.Forms.Padding(2);
            this.pic.Name = "pic";
            this.pic.Size = new System.Drawing.Size(204, 201);
            this.pic.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pic.TabIndex = 69;
            this.pic.TabStop = false;
            // 
            // btnRemove
            // 
            this.btnRemove.Animated = true;
            this.btnRemove.BackColor = System.Drawing.Color.Transparent;
            this.btnRemove.BorderRadius = 10;
            this.btnRemove.CustomImages.HoveredImage = ((System.Drawing.Image)(resources.GetObject("resource.HoveredImage")));
            this.btnRemove.CustomImages.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image")));
            this.btnRemove.CustomImages.ImageAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.btnRemove.CustomImages.ImageOffset = new System.Drawing.Point(0, -18);
            this.btnRemove.CustomImages.ImageSize = new System.Drawing.Size(65, 65);
            this.btnRemove.DisabledState.BorderColor = System.Drawing.Color.Transparent;
            this.btnRemove.DisabledState.CustomBorderColor = System.Drawing.Color.Transparent;
            this.btnRemove.DisabledState.FillColor = System.Drawing.Color.Transparent;
            this.btnRemove.DisabledState.ForeColor = System.Drawing.Color.Transparent;
            this.btnRemove.FillColor = System.Drawing.Color.Transparent;
            this.btnRemove.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnRemove.ForeColor = System.Drawing.Color.Transparent;
            this.btnRemove.HoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRemove.HoverState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(86)))), ((int)(((byte)(130)))));
            this.btnRemove.Location = new System.Drawing.Point(8, 58);
            this.btnRemove.Margin = new System.Windows.Forms.Padding(4);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(81, 77);
            this.btnRemove.TabIndex = 70;
            this.btnRemove.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnRemove.TextOffset = new System.Drawing.Point(40, -2);
            this.btnRemove.UseTransparentBackground = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            // 
            // guna2CustomGradientPanel1
            // 
            this.guna2CustomGradientPanel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.guna2CustomGradientPanel1.BorderRadius = 20;
            this.guna2CustomGradientPanel1.Controls.Add(this.btnMua);
            this.guna2CustomGradientPanel1.Controls.Add(this.guna2Panel5);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnRemove);
            this.guna2CustomGradientPanel1.Controls.Add(this.pic);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblPrice);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnMinus);
            this.guna2CustomGradientPanel1.Controls.Add(this.lblName);
            this.guna2CustomGradientPanel1.Controls.Add(this.btnPlus);
            this.guna2CustomGradientPanel1.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.guna2CustomGradientPanel1.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(150)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))), ((int)(((byte)(246)))));
            this.guna2CustomGradientPanel1.Location = new System.Drawing.Point(9, 11);
            this.guna2CustomGradientPanel1.Name = "guna2CustomGradientPanel1";
            this.guna2CustomGradientPanel1.Size = new System.Drawing.Size(1236, 225);
            this.guna2CustomGradientPanel1.TabIndex = 71;
            // 
            // btnMua
            // 
            this.btnMua.Animated = true;
            this.btnMua.BackColor = System.Drawing.Color.Transparent;
            this.btnMua.BorderRadius = 25;
            this.btnMua.CustomImages.HoveredImage = ((System.Drawing.Image)(resources.GetObject("resource.HoveredImage1")));
            this.btnMua.CustomImages.Image = ((System.Drawing.Image)(resources.GetObject("resource.Image1")));
            this.btnMua.CustomImages.ImageAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMua.CustomImages.ImageOffset = new System.Drawing.Point(10, -2);
            this.btnMua.CustomImages.ImageSize = new System.Drawing.Size(50, 50);
            this.btnMua.DisabledState.BorderColor = System.Drawing.Color.Gray;
            this.btnMua.DisabledState.CustomBorderColor = System.Drawing.Color.Gray;
            this.btnMua.DisabledState.FillColor = System.Drawing.Color.DarkGray;
            this.btnMua.DisabledState.ForeColor = System.Drawing.Color.Transparent;
            this.btnMua.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(101)))), ((int)(((byte)(208)))), ((int)(((byte)(142)))));
            this.btnMua.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.btnMua.ForeColor = System.Drawing.Color.White;
            this.btnMua.HoverState.Font = new System.Drawing.Font("Segoe UI Semibold", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnMua.HoverState.ForeColor = System.Drawing.Color.White;
            this.btnMua.Location = new System.Drawing.Point(1035, 19);
            this.btnMua.Name = "btnMua";
            this.btnMua.Size = new System.Drawing.Size(168, 75);
            this.btnMua.TabIndex = 71;
            this.btnMua.Text = "Mua";
            this.btnMua.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.btnMua.TextOffset = new System.Drawing.Point(70, -2);
            this.btnMua.UseTransparentBackground = true;
            this.btnMua.Click += new System.EventHandler(this.btnMua_Click);
            // 
            // CartItemControl
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.guna2CustomGradientPanel1);
            this.Name = "CartItemControl";
            this.Size = new System.Drawing.Size(1245, 250);
            this.Load += new System.EventHandler(this.CartItemControl_Load);
            this.guna2Panel5.ResumeLayout(false);
            this.guna2Panel5.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pic)).EndInit();
            this.guna2CustomGradientPanel1.ResumeLayout(false);
            this.guna2CustomGradientPanel1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblPrice;
        private Guna.UI2.WinForms.Guna2CircleButton btnPlus;
        private Guna.UI2.WinForms.Guna2CircleButton btnMinus;
        private Guna.UI2.WinForms.Guna2Panel guna2Panel5;
        private System.Windows.Forms.Label lblQty;
        private Guna.UI2.WinForms.Guna2PictureBox pic;
        private Guna.UI2.WinForms.Guna2Button btnRemove;
        private Guna.UI2.WinForms.Guna2CustomGradientPanel guna2CustomGradientPanel1;
        private Guna.UI2.WinForms.Guna2Button btnMua;
    }
}
