using DataBaseApp3.Models;

namespace DataBaseApp3
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {

            if (textBox2.Text.Trim().Length == 0)
                return;

            //1 اتصال به دیتابیس
            var db = new DatabaseContext();

            //2 نتضیم اطلاعات
            var person = new Person()
            {
                Name = textBox1.Text,
                Family = textBox2.Text,
                Age = int.Parse(textBox3.Text)
            };

            //3 ارسال یا ثبت اطلاعات زوی جدول معادل
            db.Persons.Add(person);

            //4 ذخیره تغییرات
            db.SaveChanges();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var db = new DatabaseContext();
            var persons = db.Persons.ToList();
            dataGridView1.DataSource = persons;
        }

        private void textBox4_TextChanged(object sender, EventArgs e)
        {
            var search = textBox4.Text.Trim();
            int.TryParse(search, out int id);
            var db = new DatabaseContext();
            var resault = db.Persons.Where(p => p.Family.Contains(search) || p.Id == id).ToList();

            dataGridView1.DataSource = resault;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var person = dataGridView1?.CurrentRow?.DataBoundItem as Person;

            //MessageBox.Show(person?.Id.ToString());

            var db = new DatabaseContext();
            db.Persons.Remove(person);
            db.SaveChanges();

            button2_Click(sender, e);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            var person = dataGridView1.CurrentRow?.DataBoundItem as Person;
            var db = new DatabaseContext();

            //db.Persons.Update(person);
            db.Persons.Update(person).CurrentValues.SetValues(person);
            db.SaveChanges();
            button2_Click(sender, e);
        }

        private void confirmThePictureToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var person = dataGridView1.CurrentRow?.DataBoundItem as Person;
            var form2 = new Form2();

            form2.person = person;
            form2.ShowDialog();


        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
