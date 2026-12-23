namespace Лабораторные_по_ОТП
{
    partial class WaybillAddForm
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
            // WaybillAddForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Name = "WaybillAddForm";
            Text = "Добавить путевой лист";
            Load += WaybillAddForm_Load;
            ResumeLayout(false);
        }
    }
}