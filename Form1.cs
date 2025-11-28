using System;
using System.Drawing;
using System.Windows.Forms;
using System.IO;
using System.Xml.Serialization;

namespace Ex1
{
    public partial class Form1 : Form
    {
        string path = @"D:\form.xml";
        InfoWindows iw = new InfoWindows();

        public Form1()
        {
            InitializeComponent();
        }

        void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                if (File.Exists(path))
                {
                    iw = Read();
                    this.Width = iw.Width;
                    this.Height = iw.Height;
                    if (!iw.Location.IsEmpty) this.Location = iw.Location;
                    this.Text = "Loaded: " + iw.Width + "x" + iw.Height;
                }
            }
            catch { }
        }

        private void Form1_FormClosing(object sender, System.ComponentModel.CancelEventArgs e)
        {
            iw.Width = this.Size.Width;
            iw.Height = this.Size.Height;
            iw.Location = this.Location;
            Write(iw);
        }

        public void Write(InfoWindows iw)
        {
            try
            {
                XmlSerializer writer = new XmlSerializer(typeof(InfoWindows));
                using (StreamWriter file = new StreamWriter(path))
                {
                    writer.Serialize(file, iw);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        public InfoWindows Read()
        {
            XmlSerializer reader = new XmlSerializer(typeof(InfoWindows));
            using (StreamReader file = new StreamReader(path))
            {
                return (InfoWindows)reader.Deserialize(file);
            }
        }
    }

    public class InfoWindows
    {
        public int Width { get; set; }
        public int Height { get; set; }
        public Point Location { get; set; }
    }
}