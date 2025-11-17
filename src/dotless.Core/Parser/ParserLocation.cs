namespace dotless.Core.Parser
{
    public class NodeLocation
    {
        public NodeLocation(int index, string source, string filename)
        {
            Index = index;
            Source = source;
            FileName = filename;
        }

        public int Index { get; set; }
        public string Source { get; set; }
        public string FileName { get; set; }
    }
}
