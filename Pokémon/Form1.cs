using Newtonsoft.Json;
using static Pokémon.DTO;
namespace Pokémon
{
    public partial class Form1 : Form
    {
        private readonly Pokemon pokemon
            ;
        public Form1()
        {
            InitializeComponent();

        }

        private async void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                string url = "https://pokeapi.co/api/v2/pokemon/charizard";

                using (HttpClient client = new HttpClient())
                {
                    var response = await client.GetStringAsync(url);

                    var pokemon = JsonConvert.DeserializeObject<DTO.Pokemon>(response);

                    // Preenche os campos
                    txtNome.Text = pokemon.nome;
                    txtaltura.Text = pokemon.altura.ToString();
                    txtpeso.Text = pokemon.peso.ToString();

                    // Tipos
                    string tipos = "";

                    foreach (var t in pokemon.tipos)
                    {
                        tipos += t.tipo.nome + " ";
                    }

                    txtTipo.Text = tipos;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}



