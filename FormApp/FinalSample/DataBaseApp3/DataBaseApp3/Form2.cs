using DataBaseApp3.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Text;
using System.Windows.Forms;

namespace DataBaseApp3
{
    public partial class Form2 : Form
    {
        public Person? person;

        public Form2()
        {
            InitializeComponent();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {
            if (person is not null)
            {
                dataGridView1.DataSource = new List<Person> { person };

                if (person.Img is not null)
                {
                    var img = Bitmap.FromFile($"{AppContext.BaseDirectory}\\images\\{person.Img}");
                    pictureBox1.BackgroundImage = img;
                    pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
                }
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            var dialog = new OpenFileDialog();
            var resault = dialog.ShowDialog();

            if (resault == DialogResult.OK)
            {
                var img = Bitmap.FromFile(dialog.FileName);
                pictureBox1.BackgroundImage = img;
                pictureBox1.BackgroundImageLayout = ImageLayout.Zoom;
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (pictureBox1.BackgroundImage is not null)
            {
                var img = pictureBox1.BackgroundImage;
                var imgFolder = $"{AppContext.BaseDirectory}\\images";
                var imgName = new Random().Next() + ".png";


            if (!Directory.Exists(imgFolder))
                Directory.CreateDirectory(imgFolder);
            
            var SaveAddress = Path.Combine(imgFolder, imgName);

                using (var stream = new FileStream(SaveAddress, FileMode.Create))
                {
                    img.Save(stream, ImageFormat.Png);
                }

                person.Img = imgName;

                var db = new DatabaseContext();
                db.Persons.Update(person).CurrentValues.SetValues(person);
                db.SaveChanges();
            }
        }
    }
}
