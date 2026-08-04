namespace HardwareContext.Runtime.Contracts;

public interface IState
{
    IContext CurrentContext { get; }
    event EventHandler<IContext>? ContextChanged;
}
