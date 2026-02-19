namespace WinFormsApp1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            string nome = HelloWorld.Text.Trim();
            if(nome.Length != 0)
            {
                MessageBox.Show($"Olá, {nome}");
                MessageBox.Show($"Olá, {nome}");
            }
        }

        private void HelloWorld_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
