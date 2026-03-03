using FairyGUI;

public abstract class ScreenBase
{
    public GComponent View { get; protected set; }
    public GComponent Popup;

    public virtual void Show()
    {
        View.visible = true;
        OnShow();
    }

    public virtual void Hide()
    {
        View.visible = false;
        OnHide();
    }

    protected virtual void OnShow() { }
    protected virtual void OnHide() { }
}
