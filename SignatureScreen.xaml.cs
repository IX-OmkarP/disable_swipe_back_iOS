namespace disable_swipe_back_iOS;

public partial class SignatureScreen : ContentPage
{
    public SignatureScreen()
    {
        InitializeComponent();
    }

    private void OnClearClicked(object sender, EventArgs e)
    {
        SignatureDrawingView.Lines.Clear();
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
