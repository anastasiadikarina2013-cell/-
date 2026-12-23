namespace Лабораторные_по_ОТП
{
    partial class BusEditForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Label lblBoardNumber;
        private System.Windows.Forms.TextBox txtBoardNumber;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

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
            this.lblBoardNumber = new System.Windows.Forms.Label();
            this.txtBoardNumber = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.SuspendLayout();

            // lblBoardNumber
            this.lblBoardNumber.AutoSize = true;
            this.lblBoardNumber.Location = new System.Drawing.Point(20, 20);
            this.lblBoardNumber.Name = "lblBoardNumber";
            this.lblBoardNumber.Size = new System.Drawing.Size(100, 13);
            this.lblBoardNumber.Text = "Бортовой номер:";

            // txtBoardNumber
            this.txtBoardNumber.Location = new System.Drawing.Point(130, 17);
            this.txtBoardNumber.Name = "txtBoardNumber";
            this.txtBoardNumber.Size = new System.Drawing.Size(200, 20);

            // lblModel
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(20, 60);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(50, 13);
            this.lblModel.Text = "Модель:";

            // txtModel
            this.txtModel.Location = new System.Drawing.Point(130, 57);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(200, 20);

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(130, 100);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(95, 30);
            this.btnSave.Text = "Сохранить";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(235, 100);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(95, 30);
            this.btnCancel.Text = "Отмена";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);

            // BusEditForm
            this.ClientSize = new System.Drawing.Size(350, 150);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.txtModel);
            this.Controls.Add(this.lblModel);
            this.Controls.Add(this.txtBoardNumber);
            this.Controls.Add(this.lblBoardNumber);
            this.Name = "BusEditForm";
            this.Text = "Добавление автобуса";
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}