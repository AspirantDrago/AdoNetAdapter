using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace AdoNetAdapter
{
    public partial class Form1 : Form
    {
        static string CONN_STR = "Data Source=aspirantdrago.ru; Initial Catalog=Chinook; Persist Security Info=True; User ID=sa; Password=Koshka800!;";

        static string QUERY = "SELECT TOP 10 * FROM Track";

        SqlConnection conn;
        DataSet ds;
        SqlDataAdapter da;

        public Form1()
        {
            InitializeComponent();
            conn = new SqlConnection(CONN_STR);
            ds = new DataSet();
        }

        private void UpdateMusic()
        {
            try
            {
                da = new SqlDataAdapter(queryBox.Text, conn);
                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                Console.WriteLine(builder.GetUpdateCommand().CommandText);
                Console.WriteLine(builder.GetInsertCommand().CommandText);
                Console.WriteLine(builder.GetDeleteCommand().CommandText);


                ds.Clear();
                da.Fill(ds, "треки");
                dataGridViewTracks.DataSource = ds.Tables["треки"];
            } catch {
                MessageBox.Show(
                    "неверный запрос",
                    "Ошибка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private void Form1_Load(object sender, System.EventArgs e)
        {
            queryBox.Text = QUERY;
        }

        private void buttonLoad_Click(object sender, System.EventArgs e)
        {
            UpdateMusic();
        }

        private void buttonSave_Click(object sender, System.EventArgs e)
        {
            da?.Update(ds, "треки");
            MessageBox.Show("Успешно сохранено");
        }
    }
}
