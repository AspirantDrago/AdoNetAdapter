using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Windows.Forms;

namespace AdoNetAdapter
{
    public partial class Form1 : Form
    {
        const string CONN_STR = "Data Source=aspirantdrago.ru; Initial Catalog=Chinook; Persist Security Info=True; User ID=sa; Password=Koshka800!;";

        const string QUERY = @"
            exec GetTopTracks 20;

            SELECT TOP 10
                AlbumId,
                Album.Title,
                Artist.Name AS 'Artist',
                Image
            FROM Album
            LEFT JOIN Artist
                ON Artist.ArtistId = Album.ArtistId;

            SELECT TOP 10 * FROM Artist;
        ";
        const string QUERY_UPDATE_ALBUM_IMAGE = @"
            UPDATE Album
            SET Image = @image_bytes
            WHERE AlbumId = @id
        ";

        const int MAX_IMAGE_SIZE = 250;

        SqlConnection conn;
        DataSet ds;
        SqlDataAdapter da;
        SqlCommand cmdUpdateAlbumImage;

        public Form1()
        {
            InitializeComponent();
            conn = new SqlConnection(CONN_STR);
            ds = new DataSet();
            cmdUpdateAlbumImage = new SqlCommand(QUERY_UPDATE_ALBUM_IMAGE, conn);
            cmdUpdateAlbumImage.Parameters.Add(new SqlParameter("@id", DbType.Int32));
            cmdUpdateAlbumImage.Parameters.Add(new SqlParameter("@image_bytes", DbType.Binary));
        }

        private void UpdateMusic()
        {
            try
            {
                da = new SqlDataAdapter(queryBox.Text, conn);
                
                var trackTblMap = da.TableMappings.Add("Table", "Треки");
                trackTblMap.ColumnMappings.Add("TrackID", "№");
                trackTblMap.ColumnMappings.Add("Name", "Название");
                trackTblMap.ColumnMappings.Add("Album", "Альбом");
                trackTblMap.ColumnMappings.Add("Artist", "Исполнитель");
                trackTblMap.ColumnMappings.Add("Genre", "Жанр");
                trackTblMap.ColumnMappings.Add("Composer", "Композитор(ы)");
                trackTblMap.ColumnMappings.Add("Time", "Длительность");

                var albumTblMap = da.TableMappings.Add("Table1", "Альбомы");
                albumTblMap.ColumnMappings.Add("AlbumId", "№");
                albumTblMap.ColumnMappings.Add("Title", "Название альбома");
                albumTblMap.ColumnMappings.Add("Artist", "Группа");
                albumTblMap.ColumnMappings.Add("Image", "Обложка");

                var artistTblMap = da.TableMappings.Add("Table2", "Артисты");
                artistTblMap.ColumnMappings.Add("ArtistId", "№");
                artistTblMap.ColumnMappings.Add("Name", "Исполнитель");

                SqlCommandBuilder builder = new SqlCommandBuilder(da);

                ds.Clear();
                da.Fill(ds);
                dataGridViewTracks.DataSource = ds.Tables["Треки"];
                dataGridViewAlbum.DataSource = ds.Tables["Альбомы"];
                dataGridViewArtist.DataSource = ds.Tables["Артисты"];
            } catch {
                ShowErrorMessage("Неверный запрос");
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
            da?.Update(ds);
            MessageBox.Show("Успешно сохранено");
        }

        private void dataGridViewAlbum_SelectionChanged(object sender, EventArgs e)
        {
            bool selected = dataGridViewAlbum.SelectedRows.Count > 0;
            buttonChangeAlbumImage.Enabled = selected;


            if (selected)
            {
                var value = dataGridViewAlbum.SelectedRows[0].Cells[3].Value;
                try
                {
                    pictureBoxAlbum.Image = Image.FromStream(new MemoryStream((byte[])value));
                }
                catch
                {
                    pictureBoxAlbum.Image = null;
                }
            } else
            {
                pictureBoxAlbum.Image = null;
            }
        }

        private void buttonChangeAlbumImage_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
                return;
            byte[] buffer;
            try
            {
                buffer = readBytesFromImageWithDownscale(openFileDialog1.FileName);
            } catch {
                ShowErrorMessage("Не удалось открыть файл");
                return;
            }
            try
            {
                int AlbumId = (int)dataGridViewAlbum.SelectedRows[0].Cells[0].Value;
                cmdUpdateAlbumImage.Parameters["@image_bytes"].Value = buffer;
                cmdUpdateAlbumImage.Parameters["@id"].Value = AlbumId;
                conn.Open();
                cmdUpdateAlbumImage.ExecuteNonQuery();
                UpdateMusic();
            }
            catch
            {
                ShowErrorMessage("Не удалось сохранить обложку");
            }
            finally
            {
                conn?.Close();
            }
        }

        private byte[] readBytesFromImageWithDownscale(string filename)
        {
            Bitmap original = (Bitmap)Image.FromFile(filename);
            double scaleWidth = original.Width / MAX_IMAGE_SIZE;
            double scaleHeight = original.Height / MAX_IMAGE_SIZE;
            double scale = Math.Min(scaleWidth, scaleHeight);
            int width = (int)(original.Width / scale);
            int height = (int)(original.Height / scale);
            Bitmap resized = new Bitmap(original, new Size(width, height));

            MemoryStream ms = new MemoryStream();
            resized.Save(ms, ImageFormat.Jpeg);
            ms.Flush();
            ms.Seek(0, SeekOrigin.Begin);
            BinaryReader br = new BinaryReader(ms);

            return br.ReadBytes((int)ms.Length);
        }

        private void ShowErrorMessage(string message)
        {
            MessageBox.Show(
                message,
                "Ошибка",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error
            );
        }
    }
}
