using dotless.Core.Abstractions;
using dotless.Core.Input;
using dotless.Core.Response;

namespace dotless.Core
{
    public class HandlerImpl
    {
        public readonly ILessEngine Engine;
        public readonly IFileReader FileReader;
        public readonly IHttp Http;
        public readonly IResponse Response;

        public HandlerImpl(IHttp http, IResponse response, ILessEngine engine, IFileReader fileReader)
        {
            Http = http;
            Response = response;
            Engine = engine;
            FileReader = fileReader;
        }

        public void Execute()
        {
            var localPath = Http.Context.Request.Url.LocalPath;

            var source = FileReader.GetFileContents(localPath);

            Response.WriteHeaders();
            Response.WriteCss(Engine.TransformToCss(source, localPath));
        }
    }
}
