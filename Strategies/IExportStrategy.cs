namespace backend.Strategies;

public interface IExportStrategy
{
    byte[] Export(object data);
    string ContentType { get; }
    string FileExtension { get; }
}
