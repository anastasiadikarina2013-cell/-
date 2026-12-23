using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Models;
using Лабораторные_по_ОТП.Repositories;

namespace Лабораторные_по_ОТП
{
    public partial class BusEditForm : Form
    {
        public Bus Result { get; private set; }

        public BusEditForm()
        {
            InitializeComponent();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Вызываем наш статический метод Create, 
                // который внутри себя проверит на пустые строки и выбросит ArgumentException
                Result = Bus.Create(txtBoardNumber.Text, txtModel.Text);

                // Если ошибки не было, закрываем форму с успехом
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (ArgumentException ex)
            {
                // Показываем сообщение об ошибке (проверка из п.6 лабы)
                MessageBox.Show(ex.Message, "Ошибка ввода", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
