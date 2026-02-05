namespace Ian_Kellenberger_MAUI_BMI;

public partial class MainPage : ContentPage
{
    private string selectedGender = "";

    public MainPage()
    {
        InitializeComponent();
    }

    // Gender Selection
    private void OnMaleTapped(object sender, EventArgs e)
    {
        selectedGender = "Male";
        MaleFrame.BorderColor = Colors.Blue;
        FemaleFrame.BorderColor = Colors.Transparent;
    }

    private void OnFemaleTapped(object sender, EventArgs e)
    {
        selectedGender = "Female";
        FemaleFrame.BorderColor = Colors.Pink;
        MaleFrame.BorderColor = Colors.Transparent;
    }

    // Slider Updates
    private void OnSliderChanged(object sender, ValueChangedEventArgs e)
    {
        WeightLabel.Text = $"{(int)WeightSlider.Value} lbs";
        HeightLabel.Text = $"{(int)HeightSlider.Value} in";
    }

    // Calculate BMI
    private async void OnCalculateClicked(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(selectedGender))
        {
            await DisplayAlert("Error", "Please select a gender.", "OK");
            return;
        }

        double weight = WeightSlider.Value;
        double height = HeightSlider.Value;

        if (height == 0)
        {
            await DisplayAlert("Error", "Height must be greater than 0.", "OK");
            return;
        }

        double bmi = (weight / (height * height)) * 703;
        BmiResultLabel.Text = $"BMI: {bmi:F1}";

        string status;
        string recommendation;

        if (selectedGender == "Male")
        {
            if (bmi < 18.5)
            {
                status = "Underweight";
                recommendation = "Increase calorie intake and focus on strength training.";
            }
            else if (bmi < 25)
            {
                status = "Normal weight";
                recommendation = "Maintain your current healthy lifestyle.";
            }
            else if (bmi < 30)
            {
                status = "Overweight";
                recommendation = "Incorporate regular exercise and balanced meals.";
            }
            else
            {
                status = "Obese";
                recommendation = "Consult a healthcare provider for a weight management plan.";
            }
        }
        else // Female
        {
            if (bmi < 18)
            {
                status = "Underweight";
                recommendation = "Focus on nutrient-dense foods and healthy weight gain.";
            }
            else if (bmi < 24)
            {
                status = "Normal weight";
                recommendation = "Continue healthy eating and regular physical activity.";
            }
            else if (bmi < 29)
            {
                status = "Overweight";
                recommendation = "Increase daily activity and reduce processed foods.";
            }
            else
            {
                status = "Obese";
                recommendation = "Seek professional guidance for long-term health improvement.";
            }
        }

        StatusLabel.Text = status;
        RecommendationLabel.Text = recommendation;
    }
}
