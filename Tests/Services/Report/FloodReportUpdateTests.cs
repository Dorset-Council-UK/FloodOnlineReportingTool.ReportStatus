using System.Data.Common;
using FloodOnlineReportingTool.Contracts.Shared;
using FloodOnlineReportingTool.Database.DbContexts;
using FloodOnlineReportingTool.Database.Models;
using FloodOnlineReportingTool.Database.Repositories;
using FloodOnlineReportingTool.Database.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using MockQueryable;
using NSubstitute;
using Tests.Data;

namespace Tests.Services.Report;

public class FloodReportUpdateTests
{
    [Theory]
    [InlineData(false, 1)]
    [InlineData(true, 1)]
    [InlineData(false, 0)]
    [InlineData(true, 0)]
    public async Task UpdateFloodReport_UpdatesScalarFieldsAndRetainsSources(bool byReference, int affectedRows)
    {
        var report = FindPotentialDuplicatesData.Property_ExactDateMatch;
        var dto = report.ToDto() with
        {
            RecordStatus = Guid.NewGuid(),
            ResponsibleCustomers = Customer.EnvironmentAgency,
            SourceRecords = [],
        };
        var interceptor = new UpdateInterceptor(affectedRows);
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseNpgsql("Host=localhost;Database=test", npgsql => npgsql.UseNetTopologySuite())
            .AddInterceptors(interceptor, interceptor.CommandInterceptor)
            .Options;
        await using var context = new ApplicationDbContext(options);
        var repository = Substitute.For<IFloodReportRepository>();
        repository.GetFloodReports().Returns(new List<FloodReport> { report }.BuildMock());
        repository.GetFloodReportByReference(report.Reference).Returns(new List<FloodReport?> { report }.BuildMock());
        var service = new FloodReportService(
            Substitute.For<ILogger<FloodReportService>>(),
            repository,
            new ConfigurationBuilder().Build(),
            Substitute.For<IFloodReportSourceDuplicateRepository>(),
            context);

        var result = byReference
            ? await service.UpdateFloodReportByReference(report.Reference, dto, TestContext.Current.CancellationToken)
            : await service.UpdateFloodReport(report.Id, dto, TestContext.Current.CancellationToken);

        Assert.NotNull(interceptor.CommandText);
        Assert.Contains("UPDATE", interceptor.CommandText, StringComparison.Ordinal);
        Assert.Contains("\"ResponsibleCustomers\"", interceptor.CommandText, StringComparison.Ordinal);
        Assert.DoesNotContain("SourceRecords", interceptor.CommandText, StringComparison.Ordinal);
        Assert.Contains(dto.RecordStatus, interceptor.ParameterValues);
        Assert.Contains((int)dto.ResponsibleCustomers, interceptor.ParameterValues);
        if (affectedRows == 0)
        {
            Assert.Null(result);
            return;
        }

        Assert.NotNull(result);
        Assert.Equal(dto.RecordStatus, result.RecordStatus);
        Assert.Equal(dto.ResponsibleCustomers, result.ResponsibleCustomers);
        Assert.Same(report.SourceRecords, result.SourceRecords);
        Assert.NotNull(result.UpdatedUtc);
        Assert.Contains(result.UpdatedUtc.Value, interceptor.ParameterValues);
    }

    private sealed class UpdateInterceptor(int affectedRows) : DbConnectionInterceptor
    {
        public string? CommandText { get; private set; }
        public object?[] ParameterValues { get; private set; } = [];

        public override ValueTask<InterceptionResult> ConnectionOpeningAsync(
            DbConnection connection, ConnectionEventData eventData, InterceptionResult result,
            CancellationToken cancellationToken = default)
        {
            return ValueTask.FromResult(InterceptionResult.Suppress());
        }

        public DbCommandInterceptor CommandInterceptor => new CommandCapture(this, affectedRows);

        private sealed class CommandCapture(UpdateInterceptor owner, int affectedRows) : DbCommandInterceptor
        {
            public override ValueTask<InterceptionResult<int>> NonQueryExecutingAsync(
                DbCommand command, CommandEventData eventData, InterceptionResult<int> result,
                CancellationToken cancellationToken = default)
            {
                owner.CommandText = command.CommandText;
                owner.ParameterValues = command.Parameters.Cast<DbParameter>().Select(parameter => parameter.Value).ToArray();
                return ValueTask.FromResult(InterceptionResult<int>.SuppressWithResult(affectedRows));
            }
        }
    }
}
