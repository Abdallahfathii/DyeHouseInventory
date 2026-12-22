using System;
using System.Windows.Forms;
using CrystalDecisions.CrystalReports.Engine;

namespace DyeHouseInventory.Forms
{
    public partial class ReportViewerForm : Form
    {
        private ReportDocument report;

        // Receipt report constructor.
        public ReportViewerForm(string reportPath, int receiptId)
            : this(reportPath, "{vw_ReceiptReport.ReceiptID} = " + receiptId)
        {
        }

        // Shared constructor for reports that use a Crystal selection formula.
        public ReportViewerForm(string reportPath, string selectionFormula)
            : this(reportPath, selectionFormula, null)
        {
        }

        // texts: اسم الـ Text Object داخل التقرير ← النص المراد كتابته فيه
        public ReportViewerForm(
            string reportPath,
            string selectionFormula,
            System.Collections.Generic.Dictionary<string, string> texts)
        {
            InitializeComponent();

            try
            {
                report = new ReportDocument();
                report.Load(reportPath);
                

                if (!string.IsNullOrWhiteSpace(selectionFormula))
                {
                    report.RecordSelectionFormula = selectionFormula;
                }

                SetReportTexts(texts);

                crystalReportViewer1.ReportSource = report;
                crystalReportViewer1.RefreshReport();
            }
            catch
            {
                if (report != null)
                {
                    report.Close();
                    report.Dispose();
                    report = null;
                }

                throw;
            }
        }
        

        // يكتب نصوصًا داخل Text Objects في التقرير (يتجاهل أي اسم غير موجود)
        private void SetReportTexts(System.Collections.Generic.Dictionary<string, string> texts)
        {
            if (texts == null || texts.Count == 0)
                return;

            foreach (ReportObject obj in report.ReportDefinition.ReportObjects)
            {
                string value;

                if (texts.TryGetValue(obj.Name, out value))
                {
                    TextObject textObject = obj as TextObject;

                    if (textObject != null)
                        textObject.Text = value;
                }
            }
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            crystalReportViewer1.ReportSource = null;

            if (report != null)
            {
                report.Close();
                report.Dispose();
                report = null;
            }

            base.OnFormClosed(e);
        }

        private void crystalReportViewer1_Load(object sender, EventArgs e)
        {
        }
    }
}
