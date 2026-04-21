using System;
using System.Drawing;
using System.Windows.Forms;

namespace Lab7_Chubykalo
{
    // =========================================================
    // ГОЛОВНЕ ВІКНО MDI
    // =========================================================
    public partial class Form1 : Form
    {
        private int childFormNumber = 1;

        public Form1()
        {
            InitializeComponent();
        }

        // --- БЛОК 1: РОБОТА З ФАЙЛАМИ ---

        private void menuNew_Click(object sender, EventArgs e)
        {
            ChildForm newChild = new ChildForm();
            newChild.MdiParent = this;
            newChild.Text = "Документ " + childFormNumber++;
            newChild.Show();
        }

        private void menuOpen_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                ChildForm newChild = new ChildForm();
                newChild.MdiParent = this;
                newChild.rtb.LoadFile(openFileDialog1.FileName);
                newChild.Text = openFileDialog1.FileName;
                newChild.Show();
            }
        }

        private void menuSave_Click(object sender, EventArgs e)
        {
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null)
            {
                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    activeChild.rtb.SaveFile(saveFileDialog1.FileName, RichTextBoxStreamType.RichText);
                    activeChild.Text = saveFileDialog1.FileName;
                    MessageBox.Show("Файл успішно збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            else
            {
                MessageBox.Show("Немає відкритого документа для збереження.", "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void menuExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // --- БЛОК 2: ФОРМАТУВАННЯ ТЕКСТУ ---

        private void menuFont_Click(object sender, EventArgs e)
        {
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null)
            {
                if (fontDialog1.ShowDialog() == DialogResult.OK)
                {
                    activeChild.rtb.SelectionFont = fontDialog1.Font;
                }
            }
        }

        // ТВІЙ НОВИЙ ФРАГМЕНТ: Зміна кольору тексту
        private void menuColor_Click(object sender, EventArgs e)
        {
            // Шукаємо активне дочірнє вікно
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;

            // Якщо вікно відкрито
            if (activeChild != null)
            {
                // Відкриваємо стандартну палітру кольорів
                if (colorDialog1.ShowDialog() == DialogResult.OK)
                {
                    // Змінюємо колір ВИДІЛЕНОГО тексту на обраний
                    activeChild.rtb.SelectionColor = colorDialog1.Color;
                }
            }
        }

        private void menuAlignLeft_Click(object sender, EventArgs e)
        {
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null) activeChild.rtb.SelectionAlignment = HorizontalAlignment.Left;
        }

        private void menuAlignCenter_Click(object sender, EventArgs e)
        {
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null) activeChild.rtb.SelectionAlignment = HorizontalAlignment.Center;
        }

        private void menuAlignRight_Click(object sender, EventArgs e)
        {
            ChildForm? activeChild = this.ActiveMdiChild as ChildForm;
            if (activeChild != null) activeChild.rtb.SelectionAlignment = HorizontalAlignment.Right;
        }

        // --- БЛОК 3: УПРАВЛІННЯ ВІКНАМИ ---

        private void menuCascade_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.Cascade);
        }

        private void menuTile_Click(object sender, EventArgs e)
        {
            this.LayoutMdi(MdiLayout.TileHorizontal);
        }

        // --- БЛОК 4: ЛОКАЛІЗАЦІЯ ІНТЕРФЕЙСУ ---

        private void menuLangUA_Click(object sender, EventArgs e)
        {
            this.Text = "MDI Текстовий Редактор (Lab 7)";
            menuFile.Text = "Файл";
            menuNew.Text = "Створити";
            menuOpen.Text = "Відкрити";
            menuSave.Text = "Зберегти (RTF)";
            menuExit.Text = "Вихід";

            menuFormat.Text = "Формат";
            menuFont.Text = "Шрифт...";
            menuColor.Text = "Колір тексту..."; // Додав переклад для кольору
            menuAlign.Text = "Вирівнювання";
            menuAlignLeft.Text = "Ліворуч";
            menuAlignCenter.Text = "По центру";
            menuAlignRight.Text = "Праворуч";

            menuWindow.Text = "Вікно";
            menuCascade.Text = "Каскадом";
            menuTile.Text = "Плиткою";
        }

        private void menuLangEN_Click(object sender, EventArgs e)
        {
            this.Text = "MDI Text Editor (Lab 7)";
            menuFile.Text = "File";
            menuNew.Text = "New";
            menuOpen.Text = "Open";
            menuSave.Text = "Save (RTF)";
            menuExit.Text = "Exit";

            menuFormat.Text = "Format";
            menuFont.Text = "Font...";
            menuColor.Text = "Color..."; // Додав переклад для кольору
            menuAlign.Text = "Alignment";
            menuAlignLeft.Text = "Left";
            menuAlignCenter.Text = "Center";
            menuAlignRight.Text = "Right";

            menuWindow.Text = "Window";
            menuCascade.Text = "Cascade";
            menuTile.Text = "Tile";
        }
    }

    // =========================================================
    // ДОЧІРНЄ ВІКНО ДОКУМЕНТА
    // =========================================================
    public class ChildForm : Form
    {
        public RichTextBox rtb;

        public ChildForm()
        {
            rtb = new RichTextBox();
            rtb.Dock = DockStyle.Fill;
            rtb.Font = new Font("Segoe UI", 12f);
            this.Controls.Add(rtb);
        }
    }
}