// This file is part of the Genova project licensed under the GNU General Public License v3.0.
// See the LICENSE file in the project root for more information.

using Microsoft.Extensions.Configuration;

namespace Genova.MetisaOrg.UnitTests;

public class Website_Tests
{
    [Fact]
    public void Website_name()
    {
        // Arrange
        string appsettings = """
            {
                "Websites": [
                    {
                        "WebsiteId": "3c6a9f55-bf34-4f2c-9d6f-21eb9f9874c1",
                        "Name": "Metisa"
                    }
                ]
            }
            """;

        IConfigurationRoot configuration = new ConfigurationBuilder()
            .AddJsonStream(new MemoryStream(System.Text.Encoding.UTF8.GetBytes(appsettings)))
            .Build();

        // Act
        Website website = new(configuration);

        // Assert
        Assert.Equal("Metisa", website.Name);
    }
}
