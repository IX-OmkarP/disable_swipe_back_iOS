namespace disable_swipe_back_iOS;

public partial class ImageEditorScreen : ContentPage
{
    public ImageEditorScreen()
    {
        InitializeComponent();
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        bool confirmed = await DisplayAlert("Leave Page", "Are you sure you want to leave this page?", "Yes", "No");
        if (confirmed)
            await Navigation.PopModalAsync();
    }

    // Android hardware back button on the modal page
    protected override bool OnBackButtonPressed()
    {
        OnBackClicked(this, EventArgs.Empty);
        return true;
    }
}
