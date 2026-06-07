namespace gd_chính
{
    partial class gdGioiHang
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(gdGioiHang));
            this.flowCartItems = new System.Windows.Forms.FlowLayoutPanel();
            this.SuspendLayout();
            // 
            // flowCartItems
            // 
            this.flowCartItems.AutoScroll = true;
            this.flowCartItems.BackColor = System.Drawing.Color.Transparent;
            this.flowCartItems.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("flowCartItems.BackgroundImage")));
            this.flowCartItems.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.flowCartItems.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCartItems.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.flowCartItems.Location = new System.Drawing.Point(0, 0);
            this.flowCartItems.Name = "flowCartItems";
            this.flowCartItems.Padding = new System.Windows.Forms.Padding(0, 0, 18, 0);
            this.flowCartItems.Size = new System.Drawing.Size(1214, 1019);
            this.flowCartItems.TabIndex = 4;
            this.flowCartItems.WrapContents = false;
            // 
            // gdGioiHang
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1214, 1019);
            this.Controls.Add(this.flowCartItems);
            this.Name = "gdGioiHang";
            this.Text = "gdGioiHang";
            this.Load += new System.EventHandler(this.gdGioiHang_Load);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.FlowLayoutPanel flowCartItems;
    }
}