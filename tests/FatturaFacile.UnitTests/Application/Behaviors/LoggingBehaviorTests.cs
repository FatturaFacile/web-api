// <copyright file="LoggingBehaviorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Behaviors;
using FatturaFacile.Application.Platform.Companies;
using FatturaFacile.UnitTests.TestDoubles;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.UnitTests.Application.Behaviors;

public sealed class LoggingBehaviorTests
{
    private readonly RecordingLogger<LoggingBehavior<GetCompanyQuery, CompanyDto>> _logger = new();

    [Fact]
    public async Task Handle_Success_LogsHandledAndReturnsResponse()
    {
        var behavior = new LoggingBehavior<GetCompanyQuery, CompanyDto>(_logger);
        var expected = new CompanyDto { Code = "C" };

        var response = await behavior.Handle(new GetCompanyQuery(Guid.NewGuid()), _ => Task.FromResult(expected), CancellationToken.None);

        Assert.Same(expected, response);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal(1000, entry.EventId);
        Assert.Contains(nameof(GetCompanyQuery), entry.Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Handle_Failure_LogsWarningAndRethrows()
    {
        var behavior = new LoggingBehavior<GetCompanyQuery, CompanyDto>(_logger);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => behavior.Handle(new GetCompanyQuery(Guid.NewGuid()), _ => throw new InvalidOperationException("boom"), CancellationToken.None));

        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Warning, entry.Level);
        Assert.Equal(1001, entry.EventId);
    }

    [Fact]
    public Task Handle_NullNext_Throws()
    {
        var behavior = new LoggingBehavior<GetCompanyQuery, CompanyDto>(_logger);

        return Assert.ThrowsAsync<ArgumentNullException>(() => behavior.Handle(new GetCompanyQuery(Guid.NewGuid()), null!, CancellationToken.None));
    }
}
