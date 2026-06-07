namespace gd_chính
{
    partial class ChatItem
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
            this.pnBubble = new Guna.UI2.WinForms.Guna2Panel();
            this.lblMsg = new System.Windows.Forms.Label();
            this.pnBubble.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnBubble
            // 
            this.pnBubble.AutoSize = true;
            this.pnBubble.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.pnBubble.BorderRadius = 20;
            this.pnBubble.Controls.Add(this.lblMsg);
            this.pnBubble.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(224)))), ((int)(((byte)(235)))));
            this.pnBubble.Location = new System.Drawing.Point(26, 16);
            this.pnBubble.Name = "pnBubble";
            this.pnBubble.Padding = new System.Windows.Forms.Padding(10);
            this.pnBubble.Size = new System.Drawing.Size(344, 107);
            this.pnBubble.TabIndex = 0;
            // 
            // lblMsg
            // 
            this.lblMsg.AutoSize = true;
            this.lblMsg.BackColor = System.Drawing.Color.Transparent;
            this.lblMsg.Font = new System.Drawing.Font("Century Gothic", 10.125F, System.Drawing.FontStyle.Bold);
            this.lblMsg.Location = new System.Drawing.Point(235, 65);
            this.lblMsg.Name = "lblMsg";
            this.lblMsg.Size = new System.Drawing.Size(96, 32);
            this.lblMsg.TabIndex = 1;
            this.lblMsg.Text = "Tư vấn";
            // 
            // ChatItem
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnBubble);
            this.Name = "ChatItem";
            this.Size = new System.Drawing.Size(390, 150);
            this.Load += new System.EventHandler(this.ChatItem_Load);
            this.pnBubble.ResumeLayout(false);
            this.pnBubble.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pnBubble;
        private System.Windows.Forms.Label lblMsg;
    }
}
