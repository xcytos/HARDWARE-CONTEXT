using HardwareContext.Runtime.Contracts;

namespace HardwareContext.Runtime.Core;

public class StateEngine : IState
{
    private IContext? _currentContext;

    public IContext CurrentContext => _currentContext!;
    public event EventHandler<IContext>? ContextChanged;

    public void UpdateContext(IContext context)
    {
        _currentContext = context;
        ContextChanged?.Invoke(this, context);
    }
}
