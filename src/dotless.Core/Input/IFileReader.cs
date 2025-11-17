namespace dotless.Core.Input
{
    public interface IFileReader
    {
        bool UseCacheDependencies { get; }
        byte[] GetBinaryFileContents(string fileName);

        string GetFileContents(string fileName);

        bool DoesFileExist(string fileName);
    }
}
