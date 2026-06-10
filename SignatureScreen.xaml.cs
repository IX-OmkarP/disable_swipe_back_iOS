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
}
