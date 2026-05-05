using System;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Windows.Forms;

namespace LabWork28
{
    public partial class Form1 : Form
    {
        private TextBox txtPath1;
        private TextBox txtPath2;
        private TextBox txtEditor;

        public Form1()
        {
            InitializeClassicUI();
        }

        private void InitializeClassicUI()
        {
            // Налаштування головного вікна (Світлий класичний дизайн)
            this.Text = "Файловий Менеджер - Класичний";
            this.Size = new Size(660, 600);
            this.BackColor = SystemColors.Control;
            this.Font = new Font("Segoe UI", 9F);
            this.FormBorderStyle = FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;

            // Текстові поля для шляхів
            Label lbl1 = new Label { Text = "Шлях 1 (Основний файл/папка):", Location = new Point(20, 15), AutoSize = true };
            txtPath1 = new TextBox { Location = new Point(20, 35), Width = 600, BorderStyle = BorderStyle.FixedSingle };

            Label lbl2 = new Label { Text = "Шлях 2 (Куди копіювати/переміщати/архів):", Location = new Point(20, 65), AutoSize = true };
            txtPath2 = new TextBox { Location = new Point(20, 85), Width = 600, BorderStyle = BorderStyle.FixedSingle };

            this.Controls.AddRange(new Control[] { lbl1, txtPath1, lbl2, txtPath2 });

            // Блок 1: Каталоги
            GroupBox gbDirs = new GroupBox { Text = "Робота з каталогами", Location = new Point(20, 120), Size = new Size(290, 100) };
            gbDirs.Controls.Add(CreateButton("Створити", 15, 25, BtnDirCreate_Click));
            gbDirs.Controls.Add(CreateButton("Видалити", 150, 25, BtnDirDelete_Click));
            gbDirs.Controls.Add(CreateButton("Копіювати", 15, 60, BtnDirCopy_Click));
            gbDirs.Controls.Add(CreateButton("Перемістити", 150, 60, BtnDirMove_Click));

            // Блок 2: Файли
            GroupBox gbFiles = new GroupBox { Text = "Робота з файлами", Location = new Point(330, 120), Size = new Size(290, 100) };
            gbFiles.Controls.Add(CreateButton("Створити", 15, 25, BtnFileCreate_Click));
            gbFiles.Controls.Add(CreateButton("Видалити", 150, 25, BtnFileDelete_Click));
            gbFiles.Controls.Add(CreateButton("Копіювати", 15, 60, BtnFileCopy_Click));
            gbFiles.Controls.Add(CreateButton("Перемістити", 150, 60, BtnFileMove_Click));

            // Блок 3: Атрибути та Архів
            GroupBox gbExtra = new GroupBox { Text = "Атрибути та ZIP-архівація", Location = new Point(20, 230), Size = new Size(600, 70) };
            gbExtra.Controls.Add(CreateButton("Приховати", 15, 25, BtnAttrHide_Click));
            gbExtra.Controls.Add(CreateButton("Зробити видимим", 150, 25, BtnAttrNormal_Click));
            gbExtra.Controls.Add(CreateButton("Створити ZIP", 310, 25, BtnZip_Click));
            gbExtra.Controls.Add(CreateButton("Розпакувати ZIP", 450, 25, BtnUnzip_Click));

            // Блок 4: Редактор
            GroupBox gbText = new GroupBox { Text = "Текстовий редактор", Location = new Point(20, 310), Size = new Size(600, 230) };
            gbText.Controls.Add(CreateButton("Прочитати файл", 15, 25, BtnTextRead_Click));
            gbText.Controls.Add(CreateButton("Зберегти файл", 150, 25, BtnTextWrite_Click));
            txtEditor = new TextBox { Location = new Point(15, 60), Size = new Size(570, 150), Multiline = true, ScrollBars = ScrollBars.Vertical, BorderStyle = BorderStyle.FixedSingle };
            gbText.Controls.Add(txtEditor);

            this.Controls.Add(gbDirs);
            this.Controls.Add(gbFiles);
            this.Controls.Add(gbExtra);
            this.Controls.Add(gbText);
        }

        private Button CreateButton(string text, int x, int y, EventHandler evt)
        {
            Button b = new Button { Text = text, Location = new Point(x, y), Size = new Size(125, 28), BackColor = SystemColors.ButtonFace, Cursor = Cursors.Hand };
            b.Click += evt;
            return b;
        }

        // --- ЛОГІКА ДЛЯ КАТАЛОГІВ ---
        private void BtnDirCreate_Click(object sender, EventArgs e) { ExecuteTask(() => Directory.CreateDirectory(txtPath1.Text)); }
        private void BtnDirDelete_Click(object sender, EventArgs e) { ExecuteTask(() => Directory.Delete(txtPath1.Text, true)); }
        private void BtnDirMove_Click(object sender, EventArgs e) { ExecuteTask(() => Directory.Move(txtPath1.Text, txtPath2.Text)); }
        private void BtnDirCopy_Click(object sender, EventArgs e) { ExecuteTask(() => CopyDirectory(txtPath1.Text, txtPath2.Text)); }

        private void CopyDirectory(string source, string target)
        {
            Directory.CreateDirectory(target);
            foreach (var file in Directory.GetFiles(source))
                File.Copy(file, Path.Combine(target, Path.GetFileName(file)), true);
            foreach (var dir in Directory.GetDirectories(source))
                CopyDirectory(dir, Path.Combine(target, Path.GetFileName(dir)));
        }

        // --- ЛОГІКА ДЛЯ ФАЙЛІВ ---
        private void BtnFileCreate_Click(object sender, EventArgs e) { ExecuteTask(() => File.Create(txtPath1.Text).Close()); }
        private void BtnFileDelete_Click(object sender, EventArgs e) { ExecuteTask(() => File.Delete(txtPath1.Text)); }
        private void BtnFileCopy_Click(object sender, EventArgs e) { ExecuteTask(() => File.Copy(txtPath1.Text, txtPath2.Text, true)); }
        private void BtnFileMove_Click(object sender, EventArgs e) { ExecuteTask(() => File.Move(txtPath1.Text, txtPath2.Text)); }

        // --- АТРИБУТИ ---
        private void BtnAttrHide_Click(object sender, EventArgs e)
        {
            ExecuteTask(() => {
                if (File.Exists(txtPath1.Text)) File.SetAttributes(txtPath1.Text, FileAttributes.Hidden);
                else if (Directory.Exists(txtPath1.Text)) new DirectoryInfo(txtPath1.Text).Attributes |= FileAttributes.Hidden;
            });
        }
        private void BtnAttrNormal_Click(object sender, EventArgs e)
        {
            ExecuteTask(() => {
                if (File.Exists(txtPath1.Text)) File.SetAttributes(txtPath1.Text, FileAttributes.Normal);
                else if (Directory.Exists(txtPath1.Text)) new DirectoryInfo(txtPath1.Text).Attributes &= ~FileAttributes.Hidden;
            });
        }

        // --- ZIP ---
        private void BtnZip_Click(object sender, EventArgs e) { ExecuteTask(() => ZipFile.CreateFromDirectory(txtPath1.Text, txtPath2.Text)); }
        private void BtnUnzip_Click(object sender, EventArgs e) { ExecuteTask(() => ZipFile.ExtractToDirectory(txtPath1.Text, txtPath2.Text)); }

        // --- ТЕКСТОВИЙ РЕДАКТОР ---
        private void BtnTextRead_Click(object sender, EventArgs e) { ExecuteTask(() => txtEditor.Text = File.ReadAllText(txtPath1.Text)); }
        private void BtnTextWrite_Click(object sender, EventArgs e) { ExecuteTask(() => File.WriteAllText(txtPath1.Text, txtEditor.Text)); }

        // Обробник помилок
        private void ExecuteTask(Action action)
        {
            try
            {
                action();
                MessageBox.Show("Дію виконано!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Помилка: " + ex.Message, "Увага", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}