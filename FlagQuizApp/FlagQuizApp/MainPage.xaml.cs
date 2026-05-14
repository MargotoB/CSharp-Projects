using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.Maui.Controls;

namespace FlagQuizApp
{
    public partial class MainPage : ContentPage
    {
        List<Country> countries = new List<Country>()
        {
            // Asia
            new Country { Name="Japan", FlagImage="japan.png", Continent="Asia" },
            new Country { Name="China", FlagImage="china.png", Continent="Asia" },
            new Country { Name="India", FlagImage="india.png", Continent="Asia" },
            new Country { Name="Thailand", FlagImage="thailand.png", Continent="Asia" },
            new Country { Name="South Korea", FlagImage="southkorea.png", Continent="Asia" },
            new Country { Name="Vietnam", FlagImage="vietnam.png", Continent="Asia" },
            new Country { Name="Singapore", FlagImage="singapore.png", Continent="Asia" },
            new Country { Name="Malaysia", FlagImage="malaysia.png", Continent="Asia" },
            new Country { Name="Indonesia", FlagImage="indonesia.png", Continent="Asia" },
            new Country { Name="Philippines", FlagImage="philippines.png", Continent="Asia" },

            // Europe
            new Country { Name="France", FlagImage="france.png", Continent="Europe" },
            new Country { Name="Germany", FlagImage="germany.png", Continent="Europe" },
            new Country { Name="Italy", FlagImage="italy.png", Continent="Europe" },
            new Country { Name="Spain", FlagImage="spain.png", Continent="Europe" },
            new Country { Name="Bulgaria", FlagImage="bulgaria.png", Continent="Europe" },
            new Country { Name="Sweden", FlagImage="sweden.png", Continent="Europe" },
            new Country { Name="Norway", FlagImage="norway.png", Continent="Europe" },
            new Country { Name="Finland", FlagImage="finland.png", Continent="Europe" },
            new Country { Name="Greece", FlagImage="greece.png", Continent="Europe" },
            new Country { Name="Portugal", FlagImage="portugal.png", Continent="Europe" },
          
            // Africa
            new Country { Name="Nigeria", FlagImage="nigeria.png", Continent="Africa" },
            new Country { Name="Egypt", FlagImage="egypt.png", Continent="Africa" },
            new Country { Name="Kenya", FlagImage="kenya.png", Continent="Africa" },
            new Country { Name="South Africa", FlagImage="southafrica.png", Continent="Africa" },
            new Country { Name="Morocco", FlagImage="morocco.png", Continent="Africa" },
            new Country { Name="Ghana", FlagImage="ghana.png", Continent="Africa" },
            new Country { Name="Ethiopia", FlagImage="ethiopia.png", Continent="Africa" },
            new Country { Name="Tanzania", FlagImage="tanzania.png", Continent="Africa" },
            new Country { Name="Algeria", FlagImage="algeria.png", Continent="Africa" },
            new Country { Name="Senegal", FlagImage="senegal.png", Continent="Africa" },
            
            // North America
            new Country { Name="Canada", FlagImage="canada.png", Continent="North America" },
            new Country { Name="USA", FlagImage="usa.png", Continent="North America" },
            new Country { Name="Mexico", FlagImage="mexico.png", Continent="North America" },
            new Country { Name="Nicaragua", FlagImage="nicaragua.png", Continent="North America" },
            new Country { Name="Cuba", FlagImage="cuba.png", Continent="North America" },
            new Country { Name="Panama", FlagImage="panama.png", Continent="North America" },
            new Country { Name="Costa Rica", FlagImage="costarica.png", Continent="North America" },
            new Country { Name="Guatemala ", FlagImage="guatemala .png", Continent="North America" },
            new Country { Name="Dominican republic", FlagImage="domrepubl.png", Continent="North America" },
            new Country { Name="Jamaica", FlagImage="jamaica.png", Continent="North America" },

            // South America
            new Country { Name="Brazil", FlagImage="brazil.png", Continent="South America" },
            new Country { Name="Argentina", FlagImage="argentina.png", Continent="South America" },
            new Country { Name="Chile", FlagImage="chile.png", Continent="South America" },
            new Country { Name="Colombia", FlagImage="colombia.png", Continent="South America" },
            new Country { Name="Peru", FlagImage="peru.png", Continent="South America" },
            new Country { Name="Venezuela", FlagImage="venezuela.png", Continent="South America" },
            new Country { Name="Ecuador", FlagImage="ecuador.png", Continent="South America" },
            new Country { Name="Bolivia", FlagImage="bolivia.png", Continent="South America" },
            new Country { Name="Uruguay", FlagImage="uruguay.png", Continent="South America" },
            new Country { Name="Paraguay", FlagImage="paraguay.png", Continent="South America" },
        };

        List<Country> currentCountries;
        int currentQuestionIndex = 0;
        int score = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void Continent_Clicked(object sender, EventArgs e)
        {
            var button = sender as Button;
            string selectedContinent = button.Text;

            currentCountries = countries
                .Where(c => c.Continent == selectedContinent)
                .OrderBy(x => Guid.NewGuid())
                .Take(10)
                .ToList();

            continentLabel.IsVisible = false;
            continentButtons.IsVisible = false;

            questionLabel.IsVisible = true;
            flagBorder.IsVisible = true;
            optionsContainer.IsVisible = true;
            scoreLabel.IsVisible = true;

            currentQuestionIndex = 0;
            score = 0;
            ShowQuestion();
        }

        private void ShowQuestion()
        {
            if (currentQuestionIndex >= currentCountries.Count)
            {
                FinishQuiz();
                return;
            }

            var question = currentCountries[currentQuestionIndex];
            flagImage.Source = question.FlagImage;

            var options = countries
                .Where(c => c.Continent == question.Continent && c.Name != question.Name)
                .OrderBy(x => Guid.NewGuid())
                .Take(3)
                .Select(c => c.Name)
                .ToList();

            options.Add(question.Name);
            var shuffledOptions = options.OrderBy(x => Guid.NewGuid()).ToList();

            ResetButtonColors();

            option1.Text = shuffledOptions[0];
            option2.Text = shuffledOptions[1];
            option3.Text = shuffledOptions[2];
            option4.Text = shuffledOptions[3];

            scoreLabel.Text = $"Question: {currentQuestionIndex + 1}/{currentCountries.Count} | Result: {score}";
        }

        private async void Answer_Clicked(object sender, EventArgs e)
        {
            var selectedButton = sender as Button;
            var correctName = currentCountries[currentQuestionIndex].Name;

            SetButtonsEnabled(false);

            if (selectedButton.Text == correctName)
            {
                selectedButton.BackgroundColor = Colors.Green;
                score++;
            }
            else
            {
                selectedButton.BackgroundColor = Colors.Red;
                HighlightCorrect(correctName);
            }

            await Task.Delay(1000);

            currentQuestionIndex++;
            SetButtonsEnabled(true);
            ShowQuestion();
        }

        private void HighlightCorrect(string correctName)
        {
            if (option1.Text == correctName) option1.BackgroundColor = Colors.Green;
            if (option2.Text == correctName) option2.BackgroundColor = Colors.Green;
            if (option3.Text == correctName) option3.BackgroundColor = Colors.Green;
            if (option4.Text == correctName) option4.BackgroundColor = Colors.Green;
        }

        private void ResetButtonColors()
        {
            option1.BackgroundColor = option2.BackgroundColor =
            option3.BackgroundColor = option4.BackgroundColor = Colors.LightGray;
        }

        private void SetButtonsEnabled(bool isEnabled)
        {
            option1.IsEnabled = option2.IsEnabled = option3.IsEnabled = option4.IsEnabled = isEnabled;
        }

        private async void FinishQuiz()
        {
            string message = "";
            string title = "";
            if (score >= 8) 
            {
                title = "Congratulations!";
                message = $"Awesome job! Result: {score}/{currentCountries.Count}";
            }
            else if (score >= 4) 
            {
                title = "Good job!";
                message = $"Nice try. Result: {score}/{currentCountries.Count}";
            }
            else
            {
                title = "Try again!";
                message = $"Don't give up. Result: {score}/{currentCountries.Count}";
            }

            await DisplayAlert(title, message, "ОК");

            continentLabel.IsVisible = true;
            continentButtons.IsVisible = true;
            questionLabel.IsVisible = false;
            flagBorder.IsVisible = false;
            optionsContainer.IsVisible = false;
            scoreLabel.IsVisible = false;
        }
    }
}
