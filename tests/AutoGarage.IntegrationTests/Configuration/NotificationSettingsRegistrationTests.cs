using AutoGarage.Application;
using AutoGarage.Application.Services.Notifications;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shouldly;

namespace AutoGarage.IntegrationTests.Configuration;

public class NotificationSettingsRegistrationTests
{
    [Theory]
    [InlineData("true", true)]
    [InlineData("false", false)]
    [InlineData("yes", false)]
    [InlineData("", false)]
    public void NotificationSettings_ShouldReadTheFlag(string value, bool expected)
    {
        var services = new ServiceCollection();
        var configuration = Configuration(new Dictionary<string, string?>
        {
            ["Settings:ServiceOrders:ApprovalDeadlineDays"] = "10",
            ["Settings:Notifications:Enabled"] = value
        });

        services.AddApplication(configuration);

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<NotificationSettings>().Enabled.ShouldBe(expected);
    }

    [Fact]
    public void NotificationSettings_WhenKeyIsAbsent_ShouldBeDisabled()
    {
        var services = new ServiceCollection();
        var configuration = Configuration(new Dictionary<string, string?>
        {
            ["Settings:ServiceOrders:ApprovalDeadlineDays"] = "10"
        });

        services.AddApplication(configuration);

        using var provider = services.BuildServiceProvider();
        provider.GetRequiredService<NotificationSettings>().Enabled.ShouldBeFalse();
    }

    private static IConfiguration Configuration(Dictionary<string, string?> values) =>
        new ConfigurationBuilder().AddInMemoryCollection(values).Build();
}
