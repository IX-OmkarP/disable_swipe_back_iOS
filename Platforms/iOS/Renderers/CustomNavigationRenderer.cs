using Microsoft.Maui.Controls.Handlers.Compatibility;
using UIKit;

namespace disable_swipe_back_iOS.Platforms.iOS.Renderers;

public class CustomNavigationRenderer : NavigationRenderer
{
    public override void ViewDidLoad()
    {
        base.ViewDidLoad();
        DisableSwipeBack();
    }

    public override void ViewWillAppear(bool animated)
    {
        base.ViewWillAppear(animated);
        DisableSwipeBack();
    }

    public override void PushViewController(UIViewController viewController, bool animated)
    {
        base.PushViewController(viewController, animated);
        DisableSwipeBack();
    }

    private void DisableSwipeBack()
    {
        if (InteractivePopGestureRecognizer != null)
            InteractivePopGestureRecognizer.Enabled = false;
    }
}
