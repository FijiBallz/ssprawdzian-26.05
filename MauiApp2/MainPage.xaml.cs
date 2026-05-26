using Microsoft.Maui.Graphics.Text;

namespace MauiApp2
{
    public partial class MainPage : ContentPage
    {
        int count = 0;
        float waga = 0;
        float wzrost = 0;
        float BMI = 0;

        public MainPage()
        {
            InitializeComponent();
        }

        private void OnCalculatedClicked(object? sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(Podajwage.Text))
            {
                waga = float.Parse(Podajwage.Text);
                wzrost = float.Parse(Podajwzrost.Text);
                BMI = waga / (wzrost * wzrost);

                if (BMI < 18.5)
                {
                    Wyswietlaniekategorii.Text = "Niedowaga";
                    Wyswietlaniekategorii.TextColor = "Blue";
                    Wyswietlaniewyniku
                }

                else if (BMI >= 18.5 && BMI < 25)
                {
                    Wyswietlaniekategorii.Text = "Waga Prawidłowa";
                    Wyswietlaniekategorii.TextColor = "green";
                    Wyswietlaniewyniku
                }

                else if (BMI >= 25 && BMI < 30)
                {
                    Wyswietlaniekategorii.Text = "Nadwaga";
                   Wyswietlaniekategorii.TextColor = "orange";
                    Wyswietlaniewyniku
                }

                else if (BMI >= 30.00)
                {
                    Wyswietlaniekategorii.Text = "Otyłość";
                    Wyswietlaniekategorii.TextColor = "red";
                    Wyswietlaniewyniku


                }
            }
        }

    }
}
