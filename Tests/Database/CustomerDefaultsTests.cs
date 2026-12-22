using FloodOnlineReportingTool.Contracts.Shared;
using FloodOnlineReportingTool.Database.DbContexts;
using FloodOnlineReportingTool.Database.Models;
using Microsoft.EntityFrameworkCore;

namespace Tests.Database;

public class CustomerDefaultsTests
{
    [Theory]
    [InlineData(typeof(FloodEvent), nameof(FloodEvent.SendingCustomer))]
    [InlineData(typeof(FloodReport), nameof(FloodReport.ResponsibleCustomers))]
    [InlineData(typeof(FloodReportSource), nameof(FloodReportSource.SendingCustomer))]
    [InlineData(typeof(FloodReportSourceDuplicate), nameof(FloodReportSourceDuplicate.SendingCustomer))]
    public void CustomerProperty_UsesDorsetAsDefaultAndSentinel(Type entityType, string propertyName)
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=test", options => options.UseNetTopologySuite())
            .Options;
        using var context = new ApplicationDbContext(options);

        var property = context.Model.FindEntityType(entityType)?.FindProperty(propertyName);

        Assert.NotNull(property);
        Assert.Equal(Customer.DorsetCouncil, property.GetDefaultValue());
        Assert.Equal(Customer.DorsetCouncil, property.Sentinel);
    }
}
