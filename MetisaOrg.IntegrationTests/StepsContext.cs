// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using Reqnroll;

namespace Genova.MetisaOrg.IntegrationTests;

[Binding]
public class StepsContext : Testing.IntegrationTests.StepsContext<Host.Program>
{
    private const string AppSettings = """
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
                        "Name": "metisa-org",
                        "WebsiteId": "3c6a9f55-bf34-4f2c-9d6f-21eb9f9874c1",
                        "TenantId": "a8d1e2b9-7c43-4c8e-b5fa-6f2d13ab90e7",
                        "Hosts": [
                            "www.metisa.org"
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

    public StepsContext() : base(AppSettings)
    {
    }
}
