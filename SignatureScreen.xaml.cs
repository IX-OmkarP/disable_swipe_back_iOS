namespace disable_swipe_back_iOS;

public partial class SignatureScreen : ContentPage
{
    public SignatureScreen()
    {
        InitializeComponent();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
#if IOS
        SetSwipeBack(false);
#endif
    }

    protected override void OnDisappearing()
    {
        base.OnDisappearing();
#if IOS
        SetSwipeBack(true);
#endif
    }

#if IOS
    private void SetSwipeBack(bool enabled)
    {
        var vc = Platform.GetCurrentUIViewController();
        if (vc?.NavigationController?.InteractivePopGestureRecognizer != null)
            vc.NavigationController.InteractivePopGestureRecognizer.Enabled = enabled;
    }
#endif

    private void OnClearClicked(object sender, EventArgs e)
    {
        SignatureDrawingView.Lines.Clear();
    }
}
