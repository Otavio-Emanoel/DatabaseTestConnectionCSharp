using MySql.Data.MySqlClient;

namespace DatabaseTestConnection
{
    public partial class HomeForm : Form
    {
        public HomeForm()
        {
            InitializeComponent();
        }

        private void inserirBtn_Click(object sender, EventArgs e)
        {
            var descricao = descriptionTxt.Text;
            var preco = priceTxt.Text;
            var serial = serialTxt.Text;
            var marca = branchTxt.Text;

            string connectionString = "Server=localhost;Database=mecanicaform;User ID=root;Password=;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "INSERT INTO pecas (descricao, preco, serial, marca) VALUES (@descricao, @preco, @serial, @marca)";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@descricao", descricao);
                        cmd.Parameters.AddWithValue("@preco", preco);
                        cmd.Parameters.AddWithValue("@serial", serial);
                        cmd.Parameters.AddWithValue("@marca", marca);

                        int resultado = cmd.ExecuteNonQuery();

                        if (resultado > 0)
                        {
                            // Adiciona no DataGridView
                            pecasCadastradas.Rows.Add(descricao, preco, serial, marca);
                            MessageBox.Show("Peça inserida com sucesso!");
                        }
                        else
                        {
                            MessageBox.Show("Nenhuma linha foi inserida.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao inserir: " + ex.Message);
            }
        }

        private void HomeForm_Load(object sender, EventArgs e)
        {
            string connectionString = "Server=localhost;Database=mecanicaform;User ID=root;Password=;";

            try
            {
                using (MySqlConnection conn = new MySqlConnection(connectionString))
                {
                    conn.Open();

                    string query = "SELECT descricao, preco, serial, marca FROM pecas";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        using (MySqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                string descricao = reader["descricao"].ToString();
                                string preco = reader["preco"].ToString();
                                string serial = reader["serial"].ToString();
                                string marca = reader["marca"].ToString();

                                // Adiciona cada linha ao DataGridView
                                pecasCadastradas.Rows.Add(descricao, preco, serial, marca);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os dados: " + ex.Message);
            }
        }
    }
}
