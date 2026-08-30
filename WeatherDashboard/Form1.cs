namespace WeatherDashboard
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "C# 12 / .NET 8 environment is working successfully.",
                "Environment Test");
        }
    }
}
