using System.IO;

namespace dotless.Core.Input
{
    public class FileReader : IFileReader
    {
        public FileReader() : this(new RelativePathResolver())
        {
        }

        public FileReader(IPathResolver pathResolver)
        {
            PathResolver = pathResolver;
        }

        public IPathResolver PathResolver { get; set; }

        public byte[] GetBinaryFileContents(string fileName)
        {
            fileName = PathResolver.GetFullPath(fileName);

            return File.ReadAllBytes(fileName);
        }

        public string GetFileContents(string fileName)
        {
            fileName = PathResolver.GetFullPath(fileName);

            return File.ReadAllText(fileName);
        }

        public bool DoesFileExist(string fileName)
        {
            fileName = PathResolver.GetFullPath(fileName);

            return File.Exists(fileName);
        }

        public bool UseCacheDependencies
        {
            get => true;
        }
    }
}
