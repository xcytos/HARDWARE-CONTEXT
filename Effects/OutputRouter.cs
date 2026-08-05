namespace HardwareContext.Runtime.Effects;

public class OutputRouter
{
    private readonly List<Outputs.IOutput> _outputs = new();

    public void AddOutput(Outputs.IOutput output) => _outputs.Add(output);

    public void Route(LightingFrame frame)
    {
        foreach (var output in _outputs)
        {
            try { output.ApplyAsync(frame); }
            catch { }
        }
    }
}
