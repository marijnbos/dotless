using System;
using System.Collections.Generic;
using dotless.Core.Parser.Tree;

namespace dotless.Core.Importers
{
    public interface IImporter
    {
        /// <summary>
        ///     A method set by the parser implementation in order to get a new parser for use in importing
        /// </summary>
        Func<Parser.Parser> Parser { get; set; }

        string CurrentDirectory { get; set; }

        /// <summary>
        ///     Get a list of the current paths, used to pass back in to alter url's after evaluation
        /// </summary>
        /// <returns></returns>
        List<string> GetCurrentPathsClone();

        /// <summary>
        ///     Imports an import and return true if successful
        /// </summary>
        ImportAction Import(Import import);

        /// <summary>
        ///     Called for every Url and allows the importer to adjust relative url's to be relative to the
        ///     primary url
        /// </summary>
        string AlterUrl(string url, List<string> pathList);

        IDisposable BeginScope(Import parent);

        /// <summary>
        ///     Resets the imports.
        /// </summary>
        void ResetImports();

        /// <summary>
        ///     Gets the already imported files
        /// </summary>
        /// <returns></returns>
        IEnumerable<string> GetImports();
    }

    /// <summary>
    ///     The action to do with the @import statement
    /// </summary>
    public enum ImportAction
    {
        /// <summary>
        ///     Import as less (process the file and include)
        /// </summary>
        ImportLess,

        /// <summary>
        ///     Import verbatim as CSS
        /// </summary>
        ImportCss,

        /// <summary>
        ///     Leave a @import statement
        /// </summary>
        LeaveImport,

        /// <summary>
        ///     Do nothing (e.g. when it is an import-once and has already been imported)
        /// </summary>
        ImportNothing
    }
}
