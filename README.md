# HowToUseWashingMachine

## Présentation de l'application

**HowToUseWashingMachine** est une application console en C# réalisée dans le cadre de la **Mission 1 — Le bon moment** (*Mission Transitions*).

Elle permet à un utilisateur de connaître le moment le plus favorable de la journée pour lancer un cycle de machine à laver en fonction de la classe énergétique de son appareil.

## Problématique

En France, l'électricité est globalement peu carbonée, mais son impact environnemental varie au cours de la journée selon les moyens de production utilisés sur le réseau (nucléaire, énergies renouvelables, centrales thermiques au gaz, importations).

**Problématique :** *À quel moment de la journée le lancement d'une machine à laver émet-il le moins de $\text{CO}_2$ en France, et combien peut-on éviter d'émettre par rapport au pire moment ?*

## Nos données

* **`data/eCO2mix.xls`** : données de production et d'intensité carbone de l'électricité en France (colonne `Heures` et `Taux de Co2` en g/kWh).  
  Source : [RTE — éCO2mix](https://www.rte-france.com/donnees-publications/eco2mix-donnees-temps-reel)
* **`data/machine.csv`** : consommation électrique d'un cycle de lavage selon la classe énergétique (`A` à `G`, en kWh).  
  Source : [ADEME — Agir pour la transition](https://agirpourlatransition.ademe.fr/particuliers/mieux-consommer/electromenager/bien-choisir-electromenager)

## Lancement

```bash
dotnet run
```
