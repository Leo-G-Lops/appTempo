using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Newtonsoft.Json;
using System.Net.Http;
using Newtonsoft.Json.Linq;

namespace AppTempo
{
    public partial class frmTempo : Form
    {
        private const string ApiKey = "a76e98b418728200c0cfb6520e085262";
        private const string ApiBaseURL = "http://api.openweathermap.org/data/2.5/weather";
        public frmTempo()
        {
            InitializeComponent();
        }

        private void frmTempo_Load(object sender, EventArgs e)
        {
            this.ActiveControl = txt_cidade;
        }

        private void btn_fechar_Click(object sender, EventArgs e)
        {
            Environment.Exit(0);
        }

        private async void btn_pesquisar_Click(object sender, EventArgs e)
        {
            string city = txt_cidade.Text.Trim();
            if (!string.IsNullOrEmpty(city))
            {
                string apiUrl = $"{ApiBaseURL}?lang=pt_br?q={city}&apiid={ApiKey}&units=metric";
                try
                {
                    string jsonResponse = await FetchDataAsync(apiUrl);
                    DisplayWeather(jsonResponse);
                }
                catch (Exception er)
                {
                    MessageBox.Show($"Erro: {er.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                
            }
            else
            {
                MessageBox.Show("Por favor, insira o nome de uma cidade.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private async Task<string> FetchDataAsync(string apiUrl)
        {
            using(HttpClient client = new HttpClient())
            {
                HttpResponseMessage response = await client.GetAsync(apiUrl);
                if (response.IsSuccessStatusCode)
                {
                    return await response.Content.ReadAsStringAsync();
                }
                else
                {
                    throw new HttpRequestException($"Erro ao acessar a API: {response.ReasonPhrase}");
                }
            }
        }

        private void DisplayWeather(string jsonResponse)
        {
            JObject data = JObject.Parse(jsonResponse);
            string nomecidade = data["name"].ToString();
            string temperatura = data["main"].ToString();
            string descricao = data["weather"][0]["descripton"].ToString();
            string umidade = data["main"]["humidity"].ToString();
            string pressao = data["main"]["pressure"].ToString();
            string pais = data["main"]["country"].ToString();
            lbl_cidade.Text = nomecidade;
            lbl_pais.Text = pais;
            lbl_descricao.Text = descricao;
            lbl_temperatura.Text = $"{temperatura} °C";
            lbl_umidade.Text = umidade + "%";
            lbl_pressao.Text = pressao + "hPa";




        }
    }
}
