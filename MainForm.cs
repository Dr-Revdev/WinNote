using System;
using System.IO;
using System.Drawing;
using System.Windows.Forms;

namespace WinCounter
{

    public class MainForm : Form
    {
        private TextBox editor;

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
        }
            
        
        

    }
}