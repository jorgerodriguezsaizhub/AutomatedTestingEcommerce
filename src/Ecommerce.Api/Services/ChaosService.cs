public enum BugTypes
{
    None,
    Checkout500,
    SlowProducts,
    EmptyProducts
}

public class ChaosService
{
    private volatile BugTypes _bugTypeInjected = BugTypes.None;

    public BugTypes CurrentBug
    {
        get => _bugTypeInjected;
        set => _bugTypeInjected = value;
    }
}