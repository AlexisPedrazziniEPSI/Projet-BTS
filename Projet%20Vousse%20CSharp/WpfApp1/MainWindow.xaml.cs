using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();

            progressBar = new ProgressBar
            {
                Height = 20,
                Margin = new Thickness(10, 0, 10, 10),
                VerticalAlignment = VerticalAlignment.Bottom,
                Minimum = 0,
                Maximum = 100
            };

            if (Content is Grid mainGrid)
            {
                mainGrid.Children.Add(progressBar);
            }
            else
            {
                // Créer une nouvelle Grid si nécessaire
                Grid newGrid = new Grid();
                if (Content != null)
                {
                    newGrid.Children.Add((UIElement)Content);
                }
                newGrid.Children.Add(progressBar);
                Content = newGrid;
            }
        }

        public string[] fileData = Array.Empty<string>();
        public string Type = "";
        private ProgressBar progressBar;

        /// <summary>
        /// Importation de fichier CSV spectacle
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var selectFile = new Microsoft.Win32.OpenFileDialog();
            selectFile.Filter = "CSV Files (*.csv)|*.csv";
            selectFile.ShowDialog();

            if (selectFile.FileName != "")
            {
                var path = selectFile;
                var fileName = path.FileName;
                var fileContent = System.IO.File.ReadAllText(fileName);

                fileData = fileContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);

                string newText = "Le fichier chargé est : " + selectFile.FileName;
                var label1 = Label1;
                label1.Content = newText;

                Buttonconf.IsEnabled = true;
                Type = "Spectacle"; // Indiquer le type de fichier importé
            }
        }

        /// <summary>
        /// Evénement de clic sur le bouton d'importation par API
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void Button_Click2(object sender, RoutedEventArgs e)
        {
            bool hasError = false; // Pour suivre si une erreur s'est produite
            if (string.IsNullOrEmpty(Type))
            {
                MessageBoxAffichage("Veuillez d'abord importer un fichier CSV.");
                return;
            }

            progressBar.Value = 0;

            if (Type == "Spectacle")
            {
                try
                {
                    // Calculer le nombre total de lignes (moins l'en-tête si présent)
                    int totalLines = fileData.Length;
                    if (totalLines > 0 && fileData[0].StartsWith("saison"))
                    {
                        totalLines--;
                    }

                    int linesProcessed = 0;

                    // Séparer les données en blocs de 50 lignes
                    for (int i = 0; i < fileData.Length; i++)
                    {
                        // Ignorer l'en-tête si présent
                        if (i == 0 && fileData[i].StartsWith("saison")) continue;

                        string[] values = fileData[i].Split(';');

                        // Vérifier que nous avons assez de valeurs
                        if (values.Length >= 17)
                        {
                            // S'assurer que les valeurs requises ne sont pas vides
                            // Vérifier individuellement chaque valeur requise et collecter les erreurs

                            var champsObligatoires = new (int Index, string Nom)[]
                            {
                        (0, "Saison"), (1, "Titre"), (2, "Description"), (3, "Artiste1"),
                        (6, "Style"), (7, "Durée"), (8, "TarifNormal"), (9, "TarifReduit"),
                        (10, "TarifEnfant"), (11, "DateHeure"), (12, "NomTheatre"), (16, "RestrictionEnfant")
                            };

                            var colonnesManquantes = champsObligatoires
                                .Where(champ => champ.Index < values.Length && string.IsNullOrWhiteSpace(values[champ.Index]))
                                .Select(champ => champ.Nom)
                                .ToList();

                            if (colonnesManquantes.Count > 0)
                            {
                                string champsManquants = string.Join(", ", colonnesManquantes);
                                MessageBoxAffichage($"Ligne {i + 1}: Données obligatoires manquantes: {champsManquants}");
                                continue; // Passer à la ligne suivante
                            }

                            // Créer un objet formaté selon PlanificationAddFormat
                            var spectacleData = new
                            {
                                Saison = values[0].Trim(),
                                Titre = values[1].Trim(),
                                Description = values[2].Trim(),
                                Artiste1 = values[3].Trim(),
                                Artiste2 = values.Length > 4 && !string.IsNullOrWhiteSpace(values[4]) ? values[4].Trim() : "",
                                Artiste3 = values.Length > 5 && !string.IsNullOrWhiteSpace(values[5]) ? values[5].Trim() : "",
                                Style = values[6].Trim(),
                                Duree = values[7].Trim(),
                                TarifNormal = values[8].Trim(),
                                TarifReduit = values[9].Trim(),
                                TarifEnfant = values[10].Trim(),
                                DateHeure = values[11].Trim(),
                                NomTheatre = values[12].Trim(),
                                Soiree1 = values.Length > 13 && !string.IsNullOrWhiteSpace(values[13]) ? values[13].Trim() : "",
                                Soiree2 = values.Length > 14 && !string.IsNullOrWhiteSpace(values[14]) ? values[14].Trim() : "",
                                Soiree3 = values.Length > 15 && !string.IsNullOrWhiteSpace(values[15]) ? values[15].Trim() : "",
                                RestrictionEnfant = values[16].Trim()
                            };

                            // Appel API avec gestion d'erreur
                            var url = "http://localhost/Vousse/AddPlanif";
                            var json = JsonSerializer.Serialize(spectacleData);
                            var content = new StringContent(json, Encoding.UTF8, "application/json");

                            using (var client = new HttpClient())
                            {
                                try
                                {
                                    var response = await client.PostAsync(url, content);

                                    if (!response.IsSuccessStatusCode)
                                    {
                                        var errorContent = await response.Content.ReadAsStringAsync();
                                        MessageBoxAffichage($"Erreur HTTP {(int)response.StatusCode} ({response.StatusCode}):\n{errorContent}");
                                        hasError = true;
                                        break; // Arrêter l'exécution en cas d'erreur
                                    }
                                    else
                                    {
                                        // Traitement réussi, on peut continuer
                                        var responseContent = await response.Content.ReadAsStringAsync();

                                        // Incrémenter le compteur de lignes traitées
                                        linesProcessed++;

                                        // Mise à jour de la barre de progression
                                        double progress = (double)linesProcessed / totalLines * 100;
                                        progressBar.Value = progress;
                                    }
                                }
                                catch (Exception ex)
                                {
                                    MessageBoxAffichage($"Erreur de connexion: {ex.Message}");
                                    hasError = true;
                                    break; // Arrêter l'exécution en cas d'erreur
                                }
                            }
                        }
                        else
                        {
                            MessageBoxAffichage($"Ligne {i + 1}: Format incorrect, nombre de colonnes insuffisant ({values.Length}/17).");
                            hasError = true;
                            break;
                        }
                    }

                    // Afficher un message de succès si tout s'est bien passé
                    if (!hasError)
                    {
                        // S'assurer que la barre de progression est à 100%
                        progressBar.Value = 100;
                        MessageBox.Show("Importation terminée avec succès !");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Erreur générale: {ex.Message}");
                }
            }
            else if (Type == "Billetterie")
            {
                // Logique pour le fichier de billetterie
                MessageBoxAffichage("Importation de fichier Billetterie non implémentée.");
            }
            else
            {
                MessageBoxAffichage("Type de fichier non reconnu.");
            }
        }

        private void ProgressBar_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {

        }

        public void MessageBoxAffichage(string message)
        {
            MessageBox.Show(message);
        }

        /// <summary>
        /// Importation de fichier CSV Billetterie
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var selectFile = new Microsoft.Win32.OpenFileDialog();
            selectFile.Filter = "CSV Files (*.csv)|*.csv";
            selectFile.ShowDialog();
            if (selectFile.FileName != "")
            {
                var path = selectFile;
                var fileName = path.FileName;
                var fileContent = System.IO.File.ReadAllText(fileName);
                fileData = fileContent.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
                string newText = "Le fichier chargé est : " + selectFile.FileName;
                var label = Label;
                label.Content = newText;
                Buttonconf.IsEnabled = true;
                Type = "Billetterie"; // Indiquer le type de fichier importé
            }
        }
    }
}