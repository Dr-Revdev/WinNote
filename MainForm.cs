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
        }

        private void BtnOpen_Click(object? sender, EventArgs e) { }
        private void BtnSave_Click(object? sender, EventArgs e) { }

        private void SaveAs() { }
    }
}