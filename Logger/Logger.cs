using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Diagnostics;

namespace Logger
{
    public partial class Logger : Form
    {
        private string filePath = @"D:\KimHieu";
        public Logger()
        {
            InitializeComponent();
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            //tao hop thoai dialog
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Text Files (*.txt)|*.txt"; //chi cho chon file txt
            openFileDialog.Title = "Chon file txt de Import";
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                filePath = openFileDialog.FileName;
                try
                {
                    // Đọc toàn bộ các dòng trong file
                    string[] lines = File.ReadAllLines(filePath);

                    // Xóa listbox cũ và nạp dữ liệu mới
                    lstLog.Items.Clear();
                    lstLog.Items.AddRange(lines);
                }
                catch (Exception ex)
                {
                    lstLog.Items.Add("chill pro tein" + ex.Message);
                }
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lstLog.Items.Clear();
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {

        }
    }
}
