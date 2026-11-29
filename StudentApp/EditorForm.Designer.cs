namespace StudentApp
{
    partial class EditorForm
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

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EditorForm));
            menuStrip = new MenuStrip();
            menuFile = new ToolStripMenuItem();
            menuFileNew = new ToolStripMenuItem();
            menuFileOpen = new ToolStripMenuItem();
            menuFileSave = new ToolStripMenuItem();
            menuFileSaveAs = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            menuFilePageSetup = new ToolStripMenuItem();
            menuFilePrint = new ToolStripMenuItem();
            menuFilePrintPreview = new ToolStripMenuItem();
            toolStripSeparator4 = new ToolStripSeparator();
            menuFileOpenWord = new ToolStripMenuItem();
            menuFileOpenExcel = new ToolStripMenuItem();
            menuFileOpenPDF = new ToolStripMenuItem();
            menuEdit = new ToolStripMenuItem();
            menuEditUndo = new ToolStripMenuItem();
            toolStripSeparator2 = new ToolStripSeparator();
            menuEditCut = new ToolStripMenuItem();
            menuEditCopy = new ToolStripMenuItem();
            menuEditPaste = new ToolStripMenuItem();
            menuEditDelete = new ToolStripMenuItem();
            toolStripSeparator3 = new ToolStripSeparator();
            selectAllToolStripMenuItem = new ToolStripMenuItem();
            menuFormat = new ToolStripMenuItem();
            menuFormatFont = new ToolStripMenuItem();
            menuFormatAlignment = new ToolStripMenuItem();
            menuFormatAlignmentLeft = new ToolStripMenuItem();
            menuFormatAlignmentCenter = new ToolStripMenuItem();
            menuFormatAlignmentRight = new ToolStripMenuItem();
            menuFormatColor = new ToolStripMenuItem();
            menuFormatColorBold = new ToolStripMenuItem();
            menuFormatColorItalic = new ToolStripMenuItem();
            menuHelp = new ToolStripMenuItem();
            menuHelpAbout = new ToolStripMenuItem();
            richTextBox1 = new RichTextBox();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            fontDialog1 = new FontDialog();
            printDocument1 = new System.Drawing.Printing.PrintDocument();
            printDialog1 = new PrintDialog();
            printPreviewDialog1 = new PrintPreviewDialog();
            colorDialog1 = new ColorDialog();
            imageList1 = new ImageList(components);
            toolStrip1 = new ToolStrip();
            btnBack = new Button();
            menuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip
            // 
            menuStrip.GripStyle = ToolStripGripStyle.Visible;
            menuStrip.ImageScalingSize = new Size(20, 20);
            menuStrip.Items.AddRange(new ToolStripItem[] { menuFile, menuEdit, menuFormat, menuHelp });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(800, 28);
            menuStrip.TabIndex = 1;
            menuStrip.Text = "menuStrip2";
            menuStrip.ItemClicked += menuStrip_ItemClicked;
            // 
            // menuFile
            // 
            menuFile.DropDownItems.AddRange(new ToolStripItem[] { menuFileNew, menuFileOpen, menuFileSave, menuFileSaveAs, toolStripSeparator1, menuFilePageSetup, menuFilePrint, menuFilePrintPreview, toolStripSeparator4, menuFileOpenWord, menuFileOpenExcel, menuFileOpenPDF });
            menuFile.Name = "menuFile";
            menuFile.Size = new Size(46, 24);
            menuFile.Text = "&File";
            // 
            // menuFileNew
            // 
            menuFileNew.Name = "menuFileNew";
            menuFileNew.Size = new Size(177, 26);
            menuFileNew.Text = "&New";
            // 
            // menuFileOpen
            // 
            menuFileOpen.Name = "menuFileOpen";
            menuFileOpen.Size = new Size(177, 26);
            menuFileOpen.Text = "&Open";
            // 
            // menuFileSave
            // 
            menuFileSave.Name = "menuFileSave";
            menuFileSave.Size = new Size(177, 26);
            menuFileSave.Text = "&Save";
            // 
            // menuFileSaveAs
            // 
            menuFileSaveAs.Name = "menuFileSaveAs";
            menuFileSaveAs.Size = new Size(177, 26);
            menuFileSaveAs.Text = "&Save As...";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(174, 6);
            // 
            // menuFilePageSetup
            // 
            menuFilePageSetup.Name = "menuFilePageSetup";
            menuFilePageSetup.Size = new Size(177, 26);
            menuFilePageSetup.Text = "&Page Setup...";
            // 
            // menuFilePrint
            // 
            menuFilePrint.Name = "menuFilePrint";
            menuFilePrint.Size = new Size(177, 26);
            menuFilePrint.Text = "&Print...";
            menuFilePrint.Click += menuFilePrint_Click;
            // 
            // menuFilePrintPreview
            // 
            menuFilePrintPreview.Name = "menuFilePrintPreview";
            menuFilePrintPreview.Size = new Size(177, 26);
            menuFilePrintPreview.Text = "&Print Preview";
            menuFilePrintPreview.Click += menuFilePrintPreview_Click;
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new Size(174, 6);
            // 
            // menuFileOpenWord
            // 
            menuFileOpenWord.Name = "menuFileOpenWord";
            menuFileOpenWord.Size = new Size(177, 26);
            menuFileOpenWord.Text = "&Open Word...";
            menuFileOpenWord.Click += menuFileOpenWord_Click;
            // 
            // menuFileOpenExcel
            // 
            menuFileOpenExcel.Name = "menuFileOpenExcel";
            menuFileOpenExcel.Size = new Size(177, 26);
            menuFileOpenExcel.Text = "&Open Excel...";
            menuFileOpenExcel.Click += menuFileOpenExcel_Click;
            // 
            // menuFileOpenPDF
            // 
            menuFileOpenPDF.Name = "menuFileOpenPDF";
            menuFileOpenPDF.Size = new Size(177, 26);
            menuFileOpenPDF.Text = "&Open PDF...";
            menuFileOpenPDF.Click += menuFileOpenPDF_Click;
            // 
            // menuEdit
            // 
            menuEdit.DropDownItems.AddRange(new ToolStripItem[] { menuEditUndo, toolStripSeparator2, menuEditCut, menuEditCopy, menuEditPaste, menuEditDelete, toolStripSeparator3, selectAllToolStripMenuItem });
            menuEdit.Name = "menuEdit";
            menuEdit.Size = new Size(49, 24);
            menuEdit.Text = "&Edit";
            // 
            // menuEditUndo
            // 
            menuEditUndo.Name = "menuEditUndo";
            menuEditUndo.Size = new Size(154, 26);
            menuEditUndo.Text = "&Undo";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new Size(151, 6);
            // 
            // menuEditCut
            // 
            menuEditCut.Name = "menuEditCut";
            menuEditCut.Size = new Size(154, 26);
            menuEditCut.Text = "&Cut";
            // 
            // menuEditCopy
            // 
            menuEditCopy.Name = "menuEditCopy";
            menuEditCopy.Size = new Size(154, 26);
            menuEditCopy.Text = "&Copy";
            // 
            // menuEditPaste
            // 
            menuEditPaste.Name = "menuEditPaste";
            menuEditPaste.Size = new Size(154, 26);
            menuEditPaste.Text = "&Paste";
            // 
            // menuEditDelete
            // 
            menuEditDelete.Name = "menuEditDelete";
            menuEditDelete.Size = new Size(154, 26);
            menuEditDelete.Text = "&Delete";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new Size(151, 6);
            // 
            // selectAllToolStripMenuItem
            // 
            selectAllToolStripMenuItem.Name = "selectAllToolStripMenuItem";
            selectAllToolStripMenuItem.Size = new Size(154, 26);
            selectAllToolStripMenuItem.Text = "&Select All";
            // 
            // menuFormat
            // 
            menuFormat.DropDownItems.AddRange(new ToolStripItem[] { menuFormatFont, menuFormatAlignment, menuFormatColor });
            menuFormat.Name = "menuFormat";
            menuFormat.Size = new Size(70, 24);
            menuFormat.Text = "&Format";
            // 
            // menuFormatFont
            // 
            menuFormatFont.Name = "menuFormatFont";
            menuFormatFont.Size = new Size(161, 26);
            menuFormatFont.Text = "&Font...";
            menuFormatFont.Click += menuFormatFont_Click;
            // 
            // menuFormatAlignment
            // 
            menuFormatAlignment.DropDownItems.AddRange(new ToolStripItem[] { menuFormatAlignmentLeft, menuFormatAlignmentCenter, menuFormatAlignmentRight });
            menuFormatAlignment.Name = "menuFormatAlignment";
            menuFormatAlignment.Size = new Size(161, 26);
            menuFormatAlignment.Text = "&Alignment";
            // 
            // menuFormatAlignmentLeft
            // 
            menuFormatAlignmentLeft.Name = "menuFormatAlignmentLeft";
            menuFormatAlignmentLeft.Size = new Size(135, 26);
            menuFormatAlignmentLeft.Text = "&Left";
            menuFormatAlignmentLeft.Click += menuFormatAlignmentLeft_Click;
            // 
            // menuFormatAlignmentCenter
            // 
            menuFormatAlignmentCenter.Name = "menuFormatAlignmentCenter";
            menuFormatAlignmentCenter.Size = new Size(135, 26);
            menuFormatAlignmentCenter.Text = "&Center";
            menuFormatAlignmentCenter.Click += menuFormatAlignmentCenter_Click;
            // 
            // menuFormatAlignmentRight
            // 
            menuFormatAlignmentRight.Name = "menuFormatAlignmentRight";
            menuFormatAlignmentRight.Size = new Size(135, 26);
            menuFormatAlignmentRight.Text = "&Right";
            menuFormatAlignmentRight.Click += menuFormatAlignmentRight_Click;
            // 
            // menuFormatColor
            // 
            menuFormatColor.DropDownItems.AddRange(new ToolStripItem[] { menuFormatColorBold, menuFormatColorItalic });
            menuFormatColor.Name = "menuFormatColor";
            menuFormatColor.Size = new Size(161, 26);
            menuFormatColor.Text = "&Color";
            menuFormatColor.Click += menuFormatColor_Click;
            // 
            // menuFormatColorBold
            // 
            menuFormatColorBold.Name = "menuFormatColorBold";
            menuFormatColorBold.Size = new Size(124, 26);
            menuFormatColorBold.Text = "&Bold";
            menuFormatColorBold.Click += menuFormatColorBold_Click;
            // 
            // menuFormatColorItalic
            // 
            menuFormatColorItalic.Name = "menuFormatColorItalic";
            menuFormatColorItalic.Size = new Size(124, 26);
            menuFormatColorItalic.Text = "&Italic";
            menuFormatColorItalic.Click += menuFormatColorItalic_Click;
            // 
            // menuHelp
            // 
            menuHelp.DropDownItems.AddRange(new ToolStripItem[] { menuHelpAbout });
            menuHelp.Name = "menuHelp";
            menuHelp.Size = new Size(55, 24);
            menuHelp.Text = "&Help";
            // 
            // menuHelpAbout
            // 
            menuHelpAbout.Name = "menuHelpAbout";
            menuHelpAbout.Size = new Size(133, 26);
            menuHelpAbout.Text = "&About";
            // 
            // richTextBox1
            // 
            richTextBox1.Location = new Point(0, 83);
            richTextBox1.Name = "richTextBox1";
            richTextBox1.Size = new Size(800, 367);
            richTextBox1.TabIndex = 2;
            richTextBox1.Text = " ";
            richTextBox1.TextChanged += richTextBox1_TextChanged;
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // printDialog1
            // 
            printDialog1.UseEXDialog = true;
            // 
            // printPreviewDialog1
            // 
            printPreviewDialog1.AutoScrollMargin = new Size(0, 0);
            printPreviewDialog1.AutoScrollMinSize = new Size(0, 0);
            printPreviewDialog1.ClientSize = new Size(400, 300);
            printPreviewDialog1.Enabled = true;
            printPreviewDialog1.Icon = (Icon)resources.GetObject("printPreviewDialog1.Icon");
            printPreviewDialog1.Name = "printPreviewDialog1";
            printPreviewDialog1.Visible = false;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "icons8-выровнять-по-левому-краю-50.png");
            imageList1.Images.SetKeyName(1, "icons8-выровнять-по-правому-краю-50.png");
            imageList1.Images.SetKeyName(2, "icons8-выровнять-по-центру-50.png");
            imageList1.Images.SetKeyName(3, "icons8-жирный-50.png");
            imageList1.Images.SetKeyName(4, "icons8-ножницы-50.png");
            imageList1.Images.SetKeyName(5, "icons8-предпросмотр-страницы-50.png");
            imageList1.Images.SetKeyName(6, "icons8-текстовый-редактор-50.png");
            imageList1.Images.SetKeyName(7, "icons8-строчная-2-50.png");
            // 
            // toolStrip1
            // 
            toolStrip1.ImageScalingSize = new Size(20, 20);
            toolStrip1.Location = new Point(0, 28);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(800, 25);
            toolStrip1.TabIndex = 3;
            toolStrip1.Text = "toolStrip1";
            // 
            // btnBack
            // 
            btnBack.Location = new Point(706, 421);
            btnBack.Name = "btnBack";
            btnBack.Size = new Size(94, 29);
            btnBack.TabIndex = 4;
            btnBack.Text = "Назад";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // EditorForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(btnBack);
            Controls.Add(toolStrip1);
            Controls.Add(richTextBox1);
            Controls.Add(menuStrip);
            Name = "EditorForm";
            Text = "Текстовый редактор";
            Load += EditorForm_Load;
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private MenuStrip menuStrip;
        private ToolStripMenuItem menuFile;
        private ToolStripMenuItem menuFileNew;
        private ToolStripMenuItem menuFileOpen;
        private ToolStripMenuItem menuFileSave;
        private ToolStripMenuItem menuFileSaveAs;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem menuFilePageSetup;
        private ToolStripMenuItem menuFilePrint;
        private ToolStripMenuItem menuEdit;
        private ToolStripMenuItem menuEditUndo;
        private ToolStripSeparator toolStripSeparator2;
        private ToolStripMenuItem menuEditCut;
        private ToolStripMenuItem menuEditCopy;
        private ToolStripMenuItem menuEditPaste;
        private ToolStripMenuItem menuEditDelete;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripMenuItem selectAllToolStripMenuItem;
        private ToolStripMenuItem menuFormat;
        private ToolStripMenuItem menuFormatFont;
        private ToolStripMenuItem menuHelp;
        private ToolStripMenuItem menuHelpAbout;
        private RichTextBox richTextBox1;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private FontDialog fontDialog1;
        private System.Drawing.Printing.PrintDocument printDocument1;
        private PrintDialog printDialog1;
        private PrintPreviewDialog printPreviewDialog1;
        private ToolStripMenuItem menuFilePrintPreview;
        private ToolStripMenuItem menuFormatAlignment;
        private ToolStripMenuItem menuFormatAlignmentLeft;
        private ToolStripMenuItem menuFormatAlignmentCenter;
        private ToolStripMenuItem menuFormatAlignmentRight;
        private ToolStripMenuItem menuFormatColor;
        private ColorDialog colorDialog1;
        private ToolStripMenuItem menuFormatColorBold;
        private ToolStripMenuItem menuFormatColorItalic;
        private ImageList imageList1;
        private ToolStrip toolStrip1;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripMenuItem menuFileOpenWord;
        private ToolStripMenuItem menuFileOpenExcel;
        private ToolStripMenuItem menuFileOpenPDF;
        private Button btnBack;
    }
}