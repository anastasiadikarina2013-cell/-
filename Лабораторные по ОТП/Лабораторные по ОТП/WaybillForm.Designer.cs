namespace Лабораторные_по_ОТП
{
    partial class WaybillForm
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

        private void InitializeComponent()
        {
            SuspendLayout();
            // 
            // WaybillForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "WaybillForm";
            Text = "Путевые листы";
            Load += WaybillForm_Load;
            ResumeLayout(false);
        }
    }
}