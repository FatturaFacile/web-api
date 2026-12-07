// <copyright file="SaveEnasarcoParameterCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Enasarco;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveEnasarcoParameterCommandHandlerTests
{
    private readonly EnasarcoHarness _harness = new();

    [Fact]
    public async Task Handle_CreatesTheParametersAndSavesThem()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        var dto = await Handler().Handle(Command(), CancellationToken.None);

        Assert.Equal((2026, "single_mandate", "10.00", "0.00", "Circular"), (dto.Year, dto.AgentType, dto.RatePercent, dto.MinimumContribution, dto.Source));
        _ = Assert.Single(_harness.Parameters.Items);
        _harness.Ledger.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_ReplacesTheFiguresOfExistingParameters()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var existing = _harness.AddParameter();

        var dto = await Handler().Handle(Command() with { RatePercent = 12m, MinimumContribution = 100m }, CancellationToken.None);

        Assert.Equal((existing.Id, "12.00", "100.00"), (dto.Id, dto.RatePercent, dto.MinimumContribution));
        _ = Assert.Single(_harness.Parameters.Items);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(Command(), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private static SaveEnasarcoParameterCommand Command() => new()
    {
        Year = 2026,
        AgentType = "single_mandate",
        RatePercent = 10m,
        AgentSharePercent = 50m,
        AnnualCeiling = 1000m,
        Source = "Circular",
    };

    private SaveEnasarcoParameterCommandHandler Handler() => new(_harness.Ledger.Access, _harness.Parameters, _harness.Ledger.UnitOfWork.Object);
}
