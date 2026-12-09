// <copyright file="ExportTaxSettlementStatementQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.TaxSettlements;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportTaxSettlementStatementQueryHandlerTests
{
    private const string Boxes = /*lang=json,strict*/ "[{\"code\":\"399\",\"amount\":\"81.00\"}]";

    private readonly VatSettlementHarness _harness = new();

    [Theory]
    [InlineData(null, "text/csv")]
    [InlineData("csv", "text/csv")]
    [InlineData("pdf", "application/pdf")]
    public async Task Handle_ExportsCsvUnlessPdfIsAsked(string? format, string contentType)
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement(figures: new VatSettlementFigures { EstvBoxesJson = Boxes });

        var file = await Handler().Handle(new ExportTaxSettlementStatementQuery(settlement.Id, format), CancellationToken.None);

        Assert.Equal(contentType, file.ContentType);
    }

    [Fact]
    public async Task Handle_RefusesASettlementWithoutSwissBoxes()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        var settlement = _harness.AddSettlement();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Handler().Handle(new ExportTaxSettlementStatementQuery(settlement.Id, null), CancellationToken.None));

        Assert.Contains("country", error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_AMissingSettlementIsNotFound()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);

        _ = await Assert.ThrowsAsync<EntityNotFoundException>(() => Handler().Handle(new ExportTaxSettlementStatementQuery(Guid.NewGuid(), null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportTaxSettlementStatementQuery(Guid.NewGuid(), null), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportTaxSettlementStatementQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements);
}
