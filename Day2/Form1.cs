using Day2.Models;

namespace Day2
{
    public partial class Form1 : Form
    {
        public Efday1Context Context = new Efday1Context();
        public Form1()
        {
            InitializeComponent();
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            loadData();
        }

        public void loadData()
        {
            var List = Context.Tests.ToList();
            if (List != null && List.Count > 0)
                dataGridView1.DataSource = List;
            else
                MessageBox.Show("No Data Found");

            textBox1.Text = string.Empty;
            textBox2.Text = string.Empty;
            textBox3.Text = string.Empty;
            label4.Text = string.Empty;
        }
        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            loadData();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            int Id = int.Parse(label4.Text);
            var test = Context.Tests.FirstOrDefault(t => t.Id == Id);
            if (test != null)
            {
                Context.Tests.Remove(test);
                Context.SaveChanges();

                loadData();
                MessageBox.Show("Data Deleted Successfully");
            }
            else
            {
                MessageBox.Show("No Data Found");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            int age = int.Parse(textBox2.Text);
            string gender = textBox3.Text;

            if (name == string.Empty || gender == string.Empty)
            {
                MessageBox.Show("Please fill all the fields");
                return;
            }
            else if (gender.Length > 1)
            {
                MessageBox.Show("Please Entre M or F");
                return;
            }
            else if (age < 0 || age > 120)
            {
                MessageBox.Show("Please Entre a valid age");
                return;
            }
            else
            {
                Test test = new Test();
                test.Name = name;
                test.Age = age;
                test.Gender = gender;
                Context.Tests.Add(test);

                Context.SaveChanges();
                loadData();
                MessageBox.Show("Data Inserted Successfully");

            }
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {

            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dataGridView1.Rows[e.RowIndex];

                label4.Text = row.Cells["Id"].Value?.ToString();
                textBox1.Text = row.Cells["Name"].Value?.ToString();
                textBox2.Text = row.Cells["Age"].Value?.ToString();
                textBox3.Text = row.Cells["Gender"].Value?.ToString();
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            int id = int.Parse(label4.Text);
            var test = Context.Tests.FirstOrDefault(t => t.Id == id);
            if (test != null)
            {
                test.Name = textBox1.Text;
                test.Age = int.Parse(textBox2.Text);
                test.Gender = textBox3.Text;
                Context.Update(test);
                Context.SaveChanges();
                loadData();
                MessageBox.Show("Data Updated Successfully");
            }

        }
    }
}
