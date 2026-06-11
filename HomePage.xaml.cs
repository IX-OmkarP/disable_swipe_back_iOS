namespace disable_swipe_back_iOS;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnSignatureScreenClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NavigationPage(new SignatureScreen()));
    }

    private async void OnImageEditorScreenClicked(object sender, EventArgs e)
    {
        await Navigation.PushModalAsync(new NavigationPage(new ImageEditorScreen()));
    }
}
