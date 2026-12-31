public enum BugTypes
{
    None,
    Checkout500,
    SlowProducts,
    EmptyProducts
}

/// <summary>
/// Holds the active bug-injection state across store requests
/// </summary>
public class ChaosService
{
    // Volatile to ensure avoiding caching this variable
    private volatile BugTypes _bugTypeInjected = BugTypes.None;

    public BugTypes CurrentBug
    {
        get => _bugTypeInjected;
        set => _bugTypeInjected = value;
    }
}