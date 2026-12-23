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
    public partial class BusForm : Form
    {
        private readonly IBusRepository _busRepository;

        public BusForm(IBusRepository busRepository)
        {
            InitializeComponent();
            _busRepository = busRepository;
        }

        private void BusForm_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dataGridViewBuses.DataSource = null;
            dataGridViewBuses.DataSource = _busRepository.GetAll();

            if (dataGridViewBuses.Columns["Id"] != null) dataGridViewBuses.Columns["Id"].Visible = false;
            if (dataGridViewBuses.Columns["BoardNumber"] != null) dataGridViewBuses.Columns["BoardNumber"].HeaderText = "Бортовой номер";
            if (dataGridViewBuses.Columns["Model"] != null) dataGridViewBuses.Columns["Model"].HeaderText = "Модель";
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new BusEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    _busRepository.Add(editForm.Result);
                    LoadData();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Более надежный способ получить выделенный объект
            if (dataGridViewBuses.SelectedRows.Count > 0)
            {
                var selectedBus = dataGridViewBuses.SelectedRows[0].DataBoundItem as Bus;
                if (selectedBus != null)
                {
                    MessageBox.Show($"Редактирование автобуса: {selectedBus.BoardNumber}");
                    // Здесь позже будет вызов формы редактирования
                    return;
                }
            }
            MessageBox.Show("Выберите автобус в таблице!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            // Проверяем именно выделенные строки
            if (dataGridViewBuses.SelectedRows.Count > 0)
            {
                var selectedBus = dataGridViewBuses.SelectedRows[0].DataBoundItem as Bus;
                if (selectedBus != null)
                {
                    var result = MessageBox.Show($"Вы уверены, что хотите удалить автобус {selectedBus.BoardNumber}?",
                                                 "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                    if (result == DialogResult.Yes)
                    {
                        _busRepository.Delete(selectedBus.Id);
                        LoadData();
                    }
                    return;
                }
            }
            MessageBox.Show("Выберите автобус для удаления!");
        }

    }
}