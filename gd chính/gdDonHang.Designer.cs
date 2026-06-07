namespace gd_chính
{
    partial class gdDonHang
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gdDonHang));
            this.flpOrders = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flpOrders
            // 
            this.flpOrders.AutoScroll = true;
            this.flpOrders.BackColor = System.Drawing.Color.Transparent;
            this.flpOrders.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("flpOrders.BackgroundImage")));
            this.flpOrders.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.flpOrders.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flpOrders.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flpOrders.Location = new System.Drawing.Point(0, 0);
            this.flpOrders.Name = "flpOrders";
            this.flpOrders.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.flpOrders.Size = new System.Drawing.Size(1214, 1019);
            this.flpOrders.TabIndex = 5;
            this.flpOrders.WrapContents = false;
            // 
            // gdDonHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 1019);
            this.Controls.Add(this.flpOrders);
            this.Name = "gdDonHang";
            this.Text = "gdDonHang";
            this.Load += new System.EventHandler(this.gdDonHang_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpOrders;
    }
}