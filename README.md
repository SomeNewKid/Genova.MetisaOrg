# Genova.MetisaCom

Genova.MetisaCom powers **[www.metisa.com](https://www.metisa.com)**, a website documenting the [Metisa Workbench](https://github.com/SomeNewKid/MetisaWorkbench), a personal project for learning how AI agents work and how to run them safely.

The site uses illustrated diagrams to show how the sandbox controls what an agent can access, how the optional harness manages the agent's interactions with a language model and its tools, and how an agent declares the capabilities it needs.

> [!WARNING]
> This website is published for review and experimentation. It should not be considered production-ready.

> [!IMPORTANT]
> Restoring the solution requires access to private Genova NuGet packages hosted on GitHub Packages. A public clone does not include feed credentials. Configure an authenticated NuGet source for the Genova packages before running the commands below.

## Installation

Install the .NET 8 SDK, then run these commands from the repository root.

```bash
dotnet restore
dotnet build --no-restore
```

## Usage

Run the included ASP.NET Core host using its HTTPS profile.

```bash
dotnet run --project MetisaCom.Host --launch-profile https
```

Open [https://localhost:7270/](https://localhost:7270/). To preview the site with only its inline essential CSS, append `?essential` to a page URL, for example [the sandbox page](https://localhost:7270/sandbox?essential). This also omits the JavaScript bundle.

Run the website's unit tests from the repository root.

```bash
dotnet test MetisaCom.UnitTests
```

## Features

* Markdown pages covering the workbench, sandbox, harness, and agent configuration
* Light and dark themes with matching diagrams and a browser-side theme preference
* Server-rendered content and navigation that work without JavaScript
* HTML modifiers that mark the current navigation link, set image dimensions, and select theme-specific illustrations
* Sitemap, robots.txt, notices, and custom error pages

## Notes

The website is part of the Genova multi-tenant ASP.NET Core platform. The included host reads [appsettings.json](MetisaCom.Host/appsettings.json) and runs the website through `Genova.Engine`. The website library embeds the Markdown pages and static assets in [MetisaCom/wwwroot](MetisaCom/wwwroot).

The [Metisa Workbench repository](https://github.com/SomeNewKid/MetisaWorkbench) contains the workbench source code and instructions for running experiments. Running the website does not require Docker or a running AI agent.

## Third-Party Notices

The website directly references [Snappier](https://www.nuget.org/packages/Snappier/1.3.1) and [ZstdSharp.Port](https://www.nuget.org/packages/ZstdSharp.Port/0.8.8). See the NuGet package metadata for licence and notice terms.

## License

The website source code is licensed under the GNU General Public License v3.0. See [LICENSE](LICENSE).

The website content is available under the [Creative Commons Attribution-NonCommercial 4.0 International licence](https://creativecommons.org/licenses/by-nc/4.0/). See [Notices](MetisaCom/wwwroot/notices.md).
