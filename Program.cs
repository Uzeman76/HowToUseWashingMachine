using System.Globalization;
using System.Text;

string[] machine = File.ReadAllLines("data/machine.csv", Encoding.UTF8);//on définit les list
string[] CO_deux = File.ReadAllLines("data/eCO2mix.xls", Encoding.Latin1);

Dictionary<string, double> consoParClasse = new Dictionary<string, double>();//J'ai pas compris cette ligne

//On définit ensuite comment découper le fichier csv
for (int i = 1; i < machine.Length; i++)
{
    string ligne = machine[i];
    if (string.IsNullOrWhiteSpace(ligne)) continue;

    string[] colonnes = ligne.Split(';');
    if (colonnes.Length < 3) continue;

    string classe = colonnes[1].Trim().ToUpper();
    double conso = double.Parse(colonnes[2].Replace(',', '.'), CultureInfo.InvariantCulture);
    consoParClasse[classe] = conso;
}

//On définit ensuite comment découper le fichier xls

int tauxMin = int.MaxValue;
string heureMin = "";
int tauxMax = int.MinValue;
string heureMax = "";

for (int i = 1; i < CO_deux.Length; i++)
{
    string ligne = CO_deux[i];
    if (string.IsNullOrWhiteSpace(ligne)) continue;

    string[] colonnes = ligne.Split('\t');
    if (colonnes.Length <= 17) continue;

    string heure = colonnes[3];
    if (int.TryParse(colonnes[17], out int tauxCo2))
    {
        if (tauxCo2 < tauxMin)
        {
            tauxMin = tauxCo2;
            heureMin = heure;
        }
        if (tauxCo2 > tauxMax)
        {
            tauxMax = tauxCo2;
            heureMax = heure;
        }
    }
}

Console.Write("Quelle est la classe énergétique de ta machine (A-G) ? ");
string classeChoisie = (Console.ReadLine() ?? "").Trim().ToUpper();

//on fais les calcul de conso de CO2 et on affiche le tout 
if (consoParClasse.TryGetValue(classeChoisie, out double consoMachine))
{
    double co2Best = tauxMin * consoMachine;
    double co2Pire = tauxMax * consoMachine;
    double ecart = co2Pire - co2Best;

    Console.WriteLine($"Meilleur moment : {heureMin} ({tauxMin} g/kWh) -> {co2Best:F2} g de CO2");
    Console.WriteLine($"Pire moment     : {heureMax} ({tauxMax} g/kWh) -> {co2Pire:F2} g de CO2");
    Console.WriteLine($"Économie réalisée : {ecart:F2} g de CO2 pour un cycle (classe {classeChoisie}, {consoMachine} kWh).");
}
else
{
    Console.WriteLine($"Classe '{classeChoisie}' introuvable dans data/machine.csv.");
}
