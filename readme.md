Ask questions or join the community using the [![Gitter](https://badges.gitter.im/Join%20Chat.svg)](https://gitter.im/dotless/dotless?utm_source=badge&utm_medium=badge&utm_campaign=pr-badge)

Build status: [![Build status](https://ci.appveyor.com/api/projects/status/fx19i667vflulava?svg=true)](https://ci.appveyor.com/project/twenzel/dotless)

|NuGet package | Version information | Description
|- | - | -
|dotless.Core | [![NuGet](https://img.shields.io/nuget/v/dotless.Core.svg)](https://nuget.org/packages/dotless.Core/) | Less compiler
|dotless.AspNetHandler | [![NuGet](https://img.shields.io/nuget/v/dotless.AspNetHandler.svg)](https://nuget.org/packages/dotless.AspNetHandler/) | ASP.NET Handler to compile less files on the fly
|dotless | [![NuGet](https://img.shields.io/nuget/v/dotless.svg)](https://nuget.org/packages/dotless/) | Backward compatible package (containing Core and ASP.NET Handler). Please upgrade to either dotless.AspNetHandler or to dotless.Core if you don't need ASP.NET stuff
|dotless.CLI | [![NuGet](https://img.shields.io/nuget/v/dotless.CLI.svg)](https://nuget.org/packages/dotless.CLI/) | Command line interface (console application) to compile less files

Security
========

**Security is a priority for this project.** Version 1.7.0 includes comprehensive security hardening:

- ✅ Path traversal protection on all file operations
- ✅ Input validation for HTTP handler requests
- ✅ Size limits to prevent denial-of-service attacks
- ✅ Secure defaults with optional relaxed settings for development

For security policy and reporting vulnerabilities, see [SECURITY.md](SECURITY.md).

For migration guidance from earlier versions, see [MIGRATION.md](MIGRATION.md).

.NET Framework version support
================
Starting with version 1.7 following .NET Frameworks are supported:

* .NET Framework 4.8 (recommended)
* .NET Framework 4.7
* .NET Framework 4.6.1
* .NET Standard 2.0 (.NET Core 2.0+, Mono 5.4+)

If your application/library doesn't run on any of these frameworks, you have to stick with version 1.6.X.

Just Want a .dll?
=================

If you don't care about the source and just want a .dll you can get a compiled release from [Github](https://github.com/dotless/dotless/downloads).

Simply select for the latest successful build and click on the "Artifacts" section, here you'll find the latest compiler exe and any dll's required.

Or use the Core [NuGet package](https://nuget.org/packages/dotless.Core/).


Whats this all about?
---------------------

This is a project to port the hugely useful Less library to the .NET world. 
It gives variables, nested rules and operators to CSS. 

For more information about the original Less project see [http://lesscss.org/](http://lesscss.org/).
For more information about how to get started with the .NET version see [http://www.dotlesscss.org/](http://www.dotlesscss.org).

ASP.NET Core Handler
--------------------
If you want to have a handler for ASP.NET Core applications please check out [WebOptimizer.Dotless](https://github.com/twenzel/WebOptimizer.Dotless).

Changelog
---------
See [CHANGELOG.md](CHANGELOG.md) for version history and release notes.


