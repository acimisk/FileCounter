using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace DXApplication1
{
    public partial class FileCounter : DevExpress.XtraEditors.XtraForm
    {
        public FileCounter()
        {
            InitializeComponent();

        }

        private void btnSelectFolder_Click(object sender, EventArgs e)
        {
            FolderBrowserDialog fbd = new FolderBrowserDialog();

            if (fbd.ShowDialog() == DialogResult.OK)
            {
                string path = fbd.SelectedPath;

                var files = Directory.GetFiles(path);

                Dictionary<string, int> uzantilar = new Dictionary<string, int>();

                foreach (string x in files)
                {
                    string ext = Path.GetExtension(x).ToLower();

                    if (uzantilar.ContainsKey(ext))
                        uzantilar[ext]++;
                    else
                        uzantilar[ext] = 1;
                }

                listBoxControl1.Items.Clear();

                foreach (var item in uzantilar)
                {
                    listBoxControl1.Items.Add($"{item.Key}: {item.Value}");
                }
            }
        }

    }
}
