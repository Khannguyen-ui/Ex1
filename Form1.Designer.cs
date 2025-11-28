namespace Ex1
{
    partial class Form1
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
            this.SuspendLayout();
            // 
            // Form1
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Name = "Form1";
            this.Text = "Form1";

            // --- TUÂN THỦ THEO HÌNH ẢNH ---
            this.Load += new System.EventHandler(this.Form1_Load);

            // Hình ảnh dùng "Closing", nên ở đây phải dùng CancelEventHandler để khớp
            this.Closing += new System.ComponentModel.CancelEventHandler(this.Form1_FormClosing);

            this.ResumeLayout(false);
        }

        #endregion
    }
}