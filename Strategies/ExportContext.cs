namespace backend.Strategies;

public class ExportContext
{
    private IExportStrategy _strategy;

    public ExportContext(IExportStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IExportStrategy strategy)
    {
        _strategy = strategy;
    }

    public (byte[] Data, string ContentType, string FileName) ExecuteExport(object data, string baseFileName)
    {
        var bytes = _strategy.Export(data);
        return (bytes, _strategy.ContentType, $"{baseFileName}.{_strategy.FileExtension}");
    }
}
