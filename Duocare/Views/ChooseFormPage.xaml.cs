using Microsoft.Maui.Controls;

namespace Duocare.Views;

public partial class ChooseFormPage : ContentPage
{
    public ChooseFormPage()
    {
        InitializeComponent();
    }

    private async void OnChildClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//ChildFormPage");
    }

    private async void OnPetClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//PetFormPage");
    }

    private async void OnCombinedClicked(object sender, EventArgs e)
    {
        await Shell.Current.GoToAsync("//CombinedFormPage");
    }
}
