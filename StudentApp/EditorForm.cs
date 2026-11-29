using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace StudentApp
{
    public partial class EditorForm : Form
    {
        public EditorForm()
        {
            InitializeComponent();

            ToolStripButton btnBold = new ToolStripButton("Bold");
            btnBold.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnBold.Image = imageList1.Images[3];
            btnBold.Click += (s, e) =>
            {
                if (richTextBox1.SelectionFont != null)
                {
                    Font f = richTextBox1.SelectionFont;
                    richTextBox1.SelectionFont = new Font(f, f.Bold ? FontStyle.Regular : FontStyle.Bold);
                }
            };
            toolStrip1.Items.Add(btnBold);

            ToolStripButton btnItalic = new ToolStripButton("Italic");
            btnItalic.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnItalic.Image = imageList1.Images[7];
            btnItalic.Click += (s, e) =>
            {
                if (richTextBox1.SelectionFont != null)
                {
                    Font f = richTextBox1.SelectionFont;
                    richTextBox1.SelectionFont = new Font(f, f.Italic ? FontStyle.Regular : FontStyle.Italic);
                }
            };
            toolStrip1.Items.Add(btnItalic);

            toolStrip1.Items.Add(new ToolStripSeparator());

            ToolStripButton btnLeft = new ToolStripButton("Left");
            btnLeft.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnLeft.Image = imageList1.Images[0];
            btnLeft.Click += (s, e) => { richTextBox1.SelectionAlignment = HorizontalAlignment.Left; };
            toolStrip1.Items.Add(btnLeft);

            ToolStripButton btnCenter = new ToolStripButton("Center");
            btnCenter.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnCenter.Image = imageList1.Images[2];
            btnCenter.Click += (s, e) => { richTextBox1.SelectionAlignment = HorizontalAlignment.Center; };
            toolStrip1.Items.Add(btnCenter);

            ToolStripButton btnRight = new ToolStripButton("Right");
            btnRight.DisplayStyle = ToolStripItemDisplayStyle.ImageAndText;
            btnRight.Image = imageList1.Images[1];
            btnRight.Click += (s, e) => { richTextBox1.SelectionAlignment = HorizontalAlignment.Right; };
            toolStrip1.Items.Add(btnRight);
        }

        private void menuFileOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK && openFileDialog1.FileName.Length > 0)
            {
                try
                {
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.RichText);
                }
                catch (ArgumentException)
                {
                    richTextBox1.LoadFile(openFileDialog1.FileName, RichTextBoxStreamType.PlainText);
                }
                this.Text = "Редактор - [" + openFileDialog1.FileName + "]";
            }
        }

        private void menuFileSaveAs_Click(object sender, EventArgs e)
        {
            if (saveFileDialog1.ShowDialog() == DialogResult.OK && saveFileDialog1.FileName.Length > 0)
            {
                richTextBox1.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
            }
        }

        private void menuEditCut_Click(object sender, EventArgs e)
        {
            richTextBox1.Cut();
        }

        private void menuEditUndo_Click(object sender, EventArgs e)
        {
            richTextBox1.Undo();
        }

        private void menuEditCopy_Click(object sender, EventArgs e)
        {
            richTextBox1.Copy();
        }

        private void menuEditPaste_Click(object sender, EventArgs e)
        {
            richTextBox1.Paste();
        }

        private void menuFormatFont_Click(object sender, EventArgs e)
        {
            if (fontDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionFont = fontDialog1.Font;
            }
        }
        private void menuHelpAbout_Click(object sender, EventArgs e)
        {
            HelpAboutForm about = new HelpAboutForm();
            about.ShowDialog();
        }

        private void printToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }
        private void printDocument1_PrintPage(object sender, System.Drawing.Printing.PrintPageEventArgs e)
        {
            e.Graphics.DrawString(richTextBox1.Text, richTextBox1.Font, Brushes.Black, 100, 100);
        }

        private void menuFilePrint_Click(object sender, EventArgs e)
        {
            printDialog1.Document = printDocument1;
            if (printDialog1.ShowDialog() == DialogResult.OK) printDocument1.Print();
        }

        private void menuFilePrintPreview_Click(object sender, EventArgs e)
        {
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {

        }

        private void menuFormatAlignmentLeft_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void menuFormatAlignmentCenter_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void menuFormatAlignmentRight_Click(object sender, EventArgs e)
        {
            richTextBox1.SelectionAlignment = HorizontalAlignment.Right;
        }

        private void menuFormatColor_Click(object sender, EventArgs e)
        {
            if (colorDialog1.ShowDialog() == DialogResult.OK)
            {
                richTextBox1.SelectionColor = colorDialog1.Color;
            }
        }

        private void menuFormatColorBold_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Bold ? FontStyle.Regular : FontStyle.Bold;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void menuFormatColorItalic_Click(object sender, EventArgs e)
        {
            if (richTextBox1.SelectionFont != null)
            {
                Font currentFont = richTextBox1.SelectionFont;
                FontStyle newStyle = currentFont.Italic ? FontStyle.Regular : FontStyle.Italic;
                richTextBox1.SelectionFont = new Font(currentFont.FontFamily, currentFont.Size, newStyle);
            }
        }

        private void menuFileOpenWord_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Word Files|*.doc;*.docx";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var wordApp = new Microsoft.Office.Interop.Word.Application();
                    wordApp.Visible = false;
                    wordApp.Documents.Open(ofd.FileName);
                    wordApp.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка (возможно, Word не установлен): " + ex.Message);
                }
            }
        }

        private void menuFileOpenExcel_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Excel Files|*.xls;*.xlsx";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var excelApp = new Microsoft.Office.Interop.Excel.Application();
                    excelApp.Visible = false;
                    excelApp.Workbooks.Open(ofd.FileName);
                    excelApp.Visible = true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Ошибка (возможно, Excel не установлен): " + ex.Message);
                }
            }
        }

        private void menuFileOpenPDF_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "PDF Files|*.pdf";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                System.Diagnostics.Process.Start(ofd.FileName);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void menuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void richTextBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void menuStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }
        private void EditorForm_Load(object sender, EventArgs e)
        {

        }
    }
}
