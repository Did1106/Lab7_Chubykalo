namespace Lab7_Chubykalo
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuFile = new System.Windows.Forms.ToolStripMenuItem();
            this.menuNew = new System.Windows.Forms.ToolStripMenuItem();
            this.menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            this.menuSave = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.menuExit = new System.Windows.Forms.ToolStripMenuItem();

            this.menuFormat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuFont = new System.Windows.Forms.ToolStripMenuItem();
            this.menuColor = new System.Windows.Forms.ToolStripMenuItem(); // Додано кнопку кольору
            this.menuAlign = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAlignLeft = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAlignCenter = new System.Windows.Forms.ToolStripMenuItem();
            this.menuAlignRight = new System.Windows.Forms.ToolStripMenuItem();

            this.menuWindow = new System.Windows.Forms.ToolStripMenuItem();
            this.menuCascade = new System.Windows.Forms.ToolStripMenuItem();
            this.menuTile = new System.Windows.Forms.ToolStripMenuItem();

            this.menuLang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLangUA = new System.Windows.Forms.ToolStripMenuItem();
            this.menuLangEN = new System.Windows.Forms.ToolStripMenuItem();

            this.openFileDialog1 = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog1 = new System.Windows.Forms.SaveFileDialog();
            this.fontDialog1 = new System.Windows.Forms.FontDialog();
            this.colorDialog1 = new System.Windows.Forms.ColorDialog(); // Додано діалог кольору

            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();

            // menuStrip1
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFile, this.menuFormat, this.menuWindow, this.menuLang});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 24);
            this.menuStrip1.TabIndex = 0;

            // menuFile
            this.menuFile.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuNew, this.menuOpen, this.menuSave, this.toolStripSeparator1, this.menuExit});
            this.menuFile.Name = "menuFile";
            this.menuFile.Text = "Файл";

            this.menuNew.Name = "menuNew";
            this.menuNew.Text = "Створити";
            this.menuNew.Click += new System.EventHandler(this.menuNew_Click);

            this.menuOpen.Name = "menuOpen";
            this.menuOpen.Text = "Відкрити";
            this.menuOpen.Click += new System.EventHandler(this.menuOpen_Click);

            this.menuSave.Name = "menuSave";
            this.menuSave.Text = "Зберегти (RTF)";
            this.menuSave.Click += new System.EventHandler(this.menuSave_Click);

            this.menuExit.Name = "menuExit";
            this.menuExit.Text = "Вихід";
            this.menuExit.Click += new System.EventHandler(this.menuExit_Click);

            // menuFormat
            this.menuFormat.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuFont, this.menuColor, this.menuAlign});
            this.menuFormat.Name = "menuFormat";
            this.menuFormat.Text = "Формат";

            this.menuFont.Name = "menuFont";
            this.menuFont.Text = "Шрифт...";
            this.menuFont.Click += new System.EventHandler(this.menuFont_Click);

            this.menuColor.Name = "menuColor";
            this.menuColor.Text = "Колір тексту...";
            this.menuColor.Click += new System.EventHandler(this.menuColor_Click);

            this.menuAlign.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuAlignLeft, this.menuAlignCenter, this.menuAlignRight});
            this.menuAlign.Name = "menuAlign";
            this.menuAlign.Text = "Вирівнювання";

            this.menuAlignLeft.Name = "menuAlignLeft";
            this.menuAlignLeft.Text = "Ліворуч";
            this.menuAlignLeft.Click += new System.EventHandler(this.menuAlignLeft_Click);

            this.menuAlignCenter.Name = "menuAlignCenter";
            this.menuAlignCenter.Text = "По центру";
            this.menuAlignCenter.Click += new System.EventHandler(this.menuAlignCenter_Click);

            this.menuAlignRight.Name = "menuAlignRight";
            this.menuAlignRight.Text = "Праворуч";
            this.menuAlignRight.Click += new System.EventHandler(this.menuAlignRight_Click);

            // menuWindow
            this.menuWindow.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuCascade, this.menuTile});
            this.menuWindow.Name = "menuWindow";
            this.menuWindow.Text = "Вікно";

            this.menuCascade.Name = "menuCascade";
            this.menuCascade.Text = "Каскадом";
            this.menuCascade.Click += new System.EventHandler(this.menuCascade_Click);

            this.menuTile.Name = "menuTile";
            this.menuTile.Text = "Плиткою";
            this.menuTile.Click += new System.EventHandler(this.menuTile_Click);

            // menuLang
            this.menuLang.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuLangUA, this.menuLangEN});
            this.menuLang.Name = "menuLang";
            this.menuLang.Text = "Мова (Language)";

            this.menuLangUA.Name = "menuLangUA";
            this.menuLangUA.Text = "Українська";
            this.menuLangUA.Click += new System.EventHandler(this.menuLangUA_Click);

            this.menuLangEN.Name = "menuLangEN";
            this.menuLangEN.Text = "English";
            this.menuLangEN.Click += new System.EventHandler(this.menuLangEN_Click);

            // openFileDialog1 & saveFileDialog1
            this.openFileDialog1.Filter = "RTF Files|*.rtf|Text Files|*.txt|All Files|*.*";
            this.saveFileDialog1.Filter = "RTF Files|*.rtf";

            // Form1
            this.ClientSize = new System.Drawing.Size(800, 500);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "MDI Текстовий Редактор (Lab 7)";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuFile;
        private System.Windows.Forms.ToolStripMenuItem menuNew;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSave;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuFormat;
        private System.Windows.Forms.ToolStripMenuItem menuFont;
        private System.Windows.Forms.ToolStripMenuItem menuColor;
        private System.Windows.Forms.ToolStripMenuItem menuAlign;
        private System.Windows.Forms.ToolStripMenuItem menuAlignLeft;
        private System.Windows.Forms.ToolStripMenuItem menuAlignCenter;
        private System.Windows.Forms.ToolStripMenuItem menuAlignRight;
        private System.Windows.Forms.ToolStripMenuItem menuWindow;
        private System.Windows.Forms.ToolStripMenuItem menuCascade;
        private System.Windows.Forms.ToolStripMenuItem menuTile;
        private System.Windows.Forms.ToolStripMenuItem menuLang;
        private System.Windows.Forms.ToolStripMenuItem menuLangUA;
        private System.Windows.Forms.ToolStripMenuItem menuLangEN;
        private System.Windows.Forms.OpenFileDialog openFileDialog1;
        private System.Windows.Forms.SaveFileDialog saveFileDialog1;
        private System.Windows.Forms.FontDialog fontDialog1;
        private System.Windows.Forms.ColorDialog colorDialog1;
    }
}