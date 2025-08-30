using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace WinNote
{

    public class MainForm : Form
    {
        private TextBox editor;
        private MenuStrip menu;
        private ToolStripMenuItem fichierMenu, editionMenu, selectionMenu;
        private ToolStripMenuItem ouvrirItem, enregistrerItems, enregistrerSousItem;
        private ToolStripMenuItem couperItem, copierItem, collerItem, toutSelectionnerItem;
        private string? currentPath;

        public MainForm()
        {
            Text = "Bloc-notes";
            ClientSize = new Size(800, 600);
            StartPosition = FormStartPosition.CenterScreen;
            editor = new TextBox
            {
                Multiline = true,
                Dock = DockStyle.Fill,
                ScrollBars = ScrollBars.Both,
                WordWrap = false,
                AcceptsTab = true,
                Font = new Font("Consolas", 11)
            };
            Controls.Add(editor);

            menu = new MenuStrip();
            MainMenuStrip = menu;
            Controls.Add(menu);

            fichierMenu = new ToolStripMenuItem("Fichier");
            ouvrirItem = new ToolStripMenuItem("Ouvrir...");
            enregistrerItems = new ToolStripMenuItem("Enregistrer");
            enregistrerSousItem = new ToolStripMenuItem("Enregister Sous...");

            ouvrirItem.Click += BtnOpen_Click;
            enregistrerItems.Click += BtnSave_Click;
            enregistrerSousItem.Click += (s, e) => SaveAs();

            fichierMenu.DropDownItems.AddRange(new ToolStripItem[] { ouvrirItem, enregistrerItems, enregistrerSousItem });
            menu.Items.Add(fichierMenu);

            editionMenu = new ToolStripMenuItem("Édition");
            couperItem = new ToolStripMenuItem("Couper", null, (s, e) => editor.Cut());
            copierItem = new ToolStripMenuItem("Copier", null, (s, e) => editor.Copy());
            collerItem = new ToolStripMenuItem("Coller", null, (s, e) => editor.Paste());
            editionMenu.DropDownItems.AddRange(new ToolStripItem[] { couperItem, copierItem, collerItem });
            menu.Items.Add(editionMenu);

            selectionMenu = new ToolStripMenuItem("Séléction");
            toutSelectionnerItem = new ToolStripMenuItem("Tout sélectionner", null, (s, e) => editor.SelectAll());
            selectionMenu.DropDownItems.Add(toutSelectionnerItem);
            menu.Items.Add(selectionMenu);

            UpdateTitle();
        }

        private void UpdateTitle()
        {
            var name = string.IsNullOrEmpty(currentPath) ? "Sans titre" : Path.GetFileName(currentPath);
            Text = $"Bloc-notes - {name}";
        }

        private void BtnOpen_Click(object? sender, EventArgs e)
        {
            using var dlg = new OpenFileDialog
            {
                Title = "Ouvrir un fichier",
                Filter = "Texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*",
                RestoreDirectory = true
            };
            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                editor.Text = File.ReadAllText(dlg.FileName);
                currentPath = dlg.FileName;
                editor.SelectionStart = editor.TextLength;
                editor.SelectionLength = 0;
                UpdateTitle();
            }
        }
        private void BtnSave_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(currentPath))
            {
                SaveAs();
                return;
            }

            try
            {
                File.WriteAllText(currentPath, editor.Text);
            }
            catch(Exception ex)
            {
                MessageBox.Show(this, $"Échec de l'enregistrement :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

        }

        private void SaveAs()
        {
            using var dlg = new SaveFileDialog
            {
                Title = "Enregistrer sous...",
                Filter = "Texte (*.txt)|*.txt|Tous les fichiers (*.*)|*.*",
                DefaultExt = "txt",
                AddExtension = true,
                OverwritePrompt = true,
                RestoreDirectory = true,
                FileName = string.IsNullOrEmpty(currentPath) ? "Sans titre.txt" : Path.GetFileName(currentPath)
            };

            if (dlg.ShowDialog(this) == DialogResult.OK)
            {
                try
                {
                    File.WriteAllText(dlg.FileName, editor.Text);
                    currentPath = dlg.FileName;
                    UpdateTitle();
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this, $"Échec de l'enregistrement :\n{ex.Message}", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}