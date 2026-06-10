namespace disable_swipe_back_iOS;

public partial class HomePage : ContentPage
{
    public HomePage()
    {
        InitializeComponent();
    }

    private async void OnSignatureScreenClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new SignatureScreen());
    }

    private async void OnImageEditorScreenClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ImageEditorScreen());
    }
}
