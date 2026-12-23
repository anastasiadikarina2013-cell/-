using System;
using System.Windows.Forms;
using Лабораторные_по_ОТП.Reports;

namespace Лабораторные_по_ОТП
{
    public partial class ReportForm : Form
    {
        private readonly WordReport _wordReport;
        private readonly ExcelReport _excelReport;
        private readonly PdfReport _pdfReport;

        private CheckBox chkBuses = null!;
        private CheckBox chkRoutes = null!;
        private CheckBox chkEmployees = null!;
        private DateTimePicker dtpFrom = null!;
        private DateTimePicker dtpTo = null!;
        private DateTimePicker dtpDate = null!;
        private Button btnWord = null!;
        private Button btnExcel = null!;
        private Button btnPdf = null!;

        public ReportForm(WordReport wordReport, ExcelReport excelReport, PdfReport pdfReport)
        {
            InitializeComponent();
            _wordReport = wordReport;
            _excelReport = excelReport;
            _pdfReport = pdfReport;
            SetupControls();
        }

        private void SetupControls()
        {
            this.Text = "Отчёты";
            this.Width = 500;
            this.Height = 400;

            var lblWord = new Label { Text = "Word (справочники):", Top = 10, Left = 10, Width = 160 };
            chkBuses = new CheckBox { Text = "Автобусы", Top = 10, Left = 180, Width = 100, Checked = true };
            chkRoutes = new CheckBox { Text = "Маршруты", Top = 10, Left = 280, Width = 100, Checked = true };
            chkEmployees = new CheckBox { Text = "Сотрудники", Top = 10, Left = 380, Width = 100, Checked = true };

            btnWord = new Button { Text = "Сформировать Word", Top = 40, Left = 180, Width = 200 };
            btnWord.Click += BtnWord_Click;

            var lblExcel = new Label { Text = "Excel (путевые листы за период):", Top = 80, Left = 10, Width = 220 };
            var lblFrom = new Label { Text = "С:", Top = 105, Left = 10, Width = 30 };
            dtpFrom = new DateTimePicker { Top = 105, Left = 40, Width = 120 };
            var lblTo = new Label { Text = "По:", Top = 105, Left = 170, Width = 30 };
            dtpTo = new DateTimePicker { Top = 105, Left = 200, Width = 120 };

            btnExcel = new Button { Text = "Сформировать Excel", Top = 135, Left = 40, Width = 200 };
            btnExcel.Click += BtnExcel_Click;

            var lblPdf = new Label { Text = "PDF (диаграмма на дату):", Top = 180, Left = 10, Width = 200 };
            dtpDate = new DateTimePicker { Top = 205, Left = 40, Width = 120 };
            btnPdf = new Button { Text = "Сформировать PDF", Top = 235, Left = 40, Width = 200 };
            btnPdf.Click += BtnPdf_Click;

            this.Controls.AddRange(new Control[]
            {
                lblWord, chkBuses, chkRoutes, chkEmployees, btnWord,
                lblExcel, lblFrom, dtpFrom, lblTo, dtpTo, btnExcel,
                lblPdf, dtpDate, btnPdf
            });
        }

        private void BtnWord_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Word (*.docx)|*.docx", FileName = "report.docx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _wordReport.Generate(sfd.FileName, chkBuses.Checked, chkRoutes.Checked, chkEmployees.Checked);
                MessageBox.Show("Word-отчёт сформирован!");
            }
        }

        private void BtnExcel_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "Excel (*.xlsx)|*.xlsx", FileName = "report.xlsx" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _excelReport.Generate(sfd.FileName, dtpFrom.Value, dtpTo.Value);
                MessageBox.Show("Excel-отчёт сформирован!");
            }
        }

        private void BtnPdf_Click(object? sender, EventArgs e)
        {
            using var sfd = new SaveFileDialog { Filter = "PDF (*.pdf)|*.pdf", FileName = "report.pdf" };
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                _pdfReport.Generate(sfd.FileName, dtpDate.Value);
                MessageBox.Show("PDF-отчёт сформирован!");
            }
        }
    }
}