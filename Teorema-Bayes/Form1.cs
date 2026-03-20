using System;

namespace Teorema_Bayes
{
    public partial class Form1 : Form
    {

        Dictionary<string, ProbabilidadPalabra> palabrasSpam = new Dictionary<string, ProbabilidadPalabra>() {

            { "gratis", new ProbabilidadPalabra() { spamp = 0.40, noSpamp = 0.15 } },
            { "urgente", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.20 } },
            { "premio", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.10} },
            { "felicidades", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.25 } },
            { "viagra", new ProbabilidadPalabra() { spamp = 0.85, noSpamp = 0.05 } },
            { "xxx", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.05 } },
            { "adulto", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.15 } }
        };

        Dictionary<string, ProbabilidadPalabra> frasesSpam = new Dictionary<string, ProbabilidadPalabra>()
        {
            { "gana dinero", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.15 } },
            { "ingresos rápidos", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.10 } },
            { "oferta limitada", new ProbabilidadPalabra() { spamp = 0.75, noSpamp = 0.20 } },
            { "dinero extra", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.15 } },
            { "sin inversión", new ProbabilidadPalabra() { spamp = 0.60, noSpamp = 0.20 } },
            { "crédito fácil", new ProbabilidadPalabra() { spamp = 0.75, noSpamp = 0.15 } },
            { "préstamo inmediato", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.20 } },
            { "actúa ahora", new ProbabilidadPalabra() { spamp = 0.85, noSpamp = 0.15 } },
            { "último aviso", new ProbabilidadPalabra() { spamp = 0.90, noSpamp = 0.10 } },
            { "tiempo limitado", new ProbabilidadPalabra() { spamp = 0.75, noSpamp = 0.25 } },
            { "no te pierdas esta oportunidad", new ProbabilidadPalabra() { spamp = 0.85, noSpamp = 0.15 } },
            { "100% gratis", new ProbabilidadPalabra() { spamp = 0.90, noSpamp = 0.05 } },
            { "has ganado", new ProbabilidadPalabra() { spamp = 0.95, noSpamp = 0.05 } },
            { "ha ganado", new ProbabilidadPalabra() { spamp = 0.95, noSpamp = 0.05 } },
            { "oferta exclusiva", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.20 } },
            { "descuento increíble", new ProbabilidadPalabra() { spamp = 0.75, noSpamp = 0.15 } },
            { "has clic aquí", new ProbabilidadPalabra() { spamp = 0.90, noSpamp = 0.10 } },
            { "verifica tu cuenta", new ProbabilidadPalabra() { spamp = 0.85, noSpamp = 0.15 } },
            { "confirmación requerida", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.25 } },
            { "acceso inmediato", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.15 } },
            { "farmacia online", new ProbabilidadPalabra() { spamp = 0.70, noSpamp = 0.10 } },
            { "perder peso rápido", new ProbabilidadPalabra() { spamp = 0.85, noSpamp = 0.10 } },
            { "suplemento milagro", new ProbabilidadPalabra() { spamp = 0.95, noSpamp = 0.05 } },
            { "citas calientes", new ProbabilidadPalabra() { spamp = 0.90, noSpamp = 0.05 } },
            { "contenido exclusivo", new ProbabilidadPalabra() { spamp = 0.80, noSpamp = 0.20 } },
        };

        double probabilidadFinal = 0;
        List<ProbabilidadPalabra> palabrasQueSpam = new List<ProbabilidadPalabra>(); 

        public Form1()
        {
            InitializeComponent();
        }



        private void button1_Click(object sender, EventArgs e)
        {
            List<ProbabilidadPalabra> palabrasEncontradas = new List<ProbabilidadPalabra>();
            string messaje = txtMessage.Text.ToLower();
            string[] words = messaje.Split(new char[] { ' ', '.', ',', '\r', '\n', '!', '?' }, StringSplitOptions.RemoveEmptyEntries);

            foreach (string word in words)
            {
                if (palabrasSpam.ContainsKey(word))
                {
                    palabrasSpam[word].palabra = word;
                    palabrasEncontradas.Add(palabrasSpam[word]);

                }
            }

            foreach (var phrase in frasesSpam.Keys)
            {
                if (messaje.Contains(phrase))
                {
                    frasesSpam[phrase].palabra = phrase;
                    palabrasEncontradas.Add(frasesSpam[phrase]);
                }

            }

            double proSpam = Math.Log(0.5);
            double proNoSpam = Math.Log(0.5);
            double probabilidadSpam = 0;
            string mostrarDetalles = "";

            probabilidadFinal = probabilidadSpam;
            palabrasQueSpam = palabrasEncontradas;
            proBarra.Value = 0;
            timer1.Start();


            if (palabrasEncontradas.Count == 0)
            {
                proSpam = 0.5;
                proNoSpam = 0.5;
                probabilidadSpam = 0;
               
            }
            else
            {
                foreach (var i in palabrasEncontradas)
                {
                    proSpam += Math.Log(i.spamp);
                    proNoSpam += Math.Log(i.noSpamp);
                   

                }

                double resultadoSpam = Math.Exp(proSpam);
                double resultadoNoSpam = Math.Exp(proNoSpam);

                probabilidadSpam = (resultadoSpam / (resultadoSpam + resultadoNoSpam)) * 100;

                probabilidadFinal = probabilidadSpam;
                palabrasQueSpam = palabrasEncontradas;
                proBarra.Value = 0;
                timer1.Start();

            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            txtDetalles.Clear();
            txbResult.Clear();
            txtMessage.Clear();
            proBarra.Value = 0;
            probabilidadFinal = 0;
            palabrasQueSpam.Clear();
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            if (proBarra.Value + proBarra.Step <= proBarra.Maximum)
            {
                proBarra.Value += proBarra.Step;

            }
            else
            {
                timer1.Stop();

                txbResult.Text = $"Probabilidad de ser spam: {probabilidadFinal:F2}%";
                if (palabrasQueSpam.Count == 0)
                {
                    txbResult.Text = $"Probabilidad de ser spam: {probabilidadFinal:F2}%";
                    if (probabilidadFinal <= 0)
                    {
                        txtDetalles.Text = "No se encontraron palabras o frases relacionadas con spam. La probabilidad se basa únicamente en la probabilidad previa.";

                    }
                }
                else
                {
                    string mostrarDetalles = "";
                    foreach (var i in palabrasQueSpam)
                    {
                        mostrarDetalles += $"Palabra/Frase: '{i.palabra}', Probabilidad de Spam: {i.spamp} \r\n";
                    }
                    txtDetalles.Text = mostrarDetalles;
                }

            }
        }
    }
}
