namespace HardwareContext.Runtime.Contracts;

public interface ICapability
{
    string Name { get; }
    bool IsSupported { get; }
    IReadOnlyDictionary<string, object> Properties { get; }
}
