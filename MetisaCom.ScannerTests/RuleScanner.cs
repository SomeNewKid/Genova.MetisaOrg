// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using System.Text;
using Genova.Crawler;
using Genova.Scanner;
using Genova.Testing.ScannerTests;
using Microsoft.Extensions.Configuration;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace Genova.MetisaCom.ScannerTests;

[TestClass]
public class RuleScanner : RuleScanner_Base<Host.Program>
{
    readonly Website _website;

    public RuleScanner()
    {
        using MemoryStream stream = new(Encoding.UTF8.GetBytes(AppSettings));
        IConfiguration configuration = new ConfigurationBuilder().AddJsonStream(stream).Build();
        _website = new(configuration);
    }

    protected override string AppSettings
    {
        get
        {
            return """
                {
                  "Logging": {
                    "LogLevel": {
                      "Default": "Information",
                      "Microsoft.AspNetCore": "Warning",
                      "Microsoft.AspNetCore.Mvc.Razor": "Debug",
                      "Microsoft.ReverseProxy.Matching": "Debug",
                      "Microsoft.Hosting.Lifetime": "Information"
                    }
                  },
                  "AllowedHosts": "*",
                    "Websites": [
                        {
                            "Name": "metisa-com",
                            "WebsiteId": "3c6a9f55-bf34-4f2c-9d6f-21eb9f9874c1",
                            "TenantId": "a8d1e2b9-7c43-4c8e-b5fa-6f2d13ab90e7",
                            "Hosts": [
                                "localhost:7287",
                                "www.metisa.com"
                            ],
                            "Settings": {
                                "Setting1": "Value7.1",
                                "Setting2": "Value7.2"
                            },
                            "Localization": {
                                "DefaultCulture": "en"
                            }
                        }
                    ]
                }        
                """;
        }
    }

    protected override string Host
    {
        get
        {
            return "https://www.metisa.com";
        }
    }

    protected override CrawlOptions CrawlOptions
    {
        get
        {
            return new CrawlOptions
            {
                PauseBetweenRequests = 100,
                StartingPaths = ["/hello/scanner"],
            };
        }
    }

    protected override ScanOptions ScanOptions
    {
        get
        {
            return new()
            {
                CorsPolicy = _website.GetCorsPolicy(),
                Thoroughness = 0.5m,
            };
        }
    }
}
