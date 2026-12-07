// <copyright file="ExportWithholdingCertificationQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;
using FatturaFacile.Application.Ledger.Withholding;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class ExportWithholdingCertificationQueryHandlerTests
{
    private readonly WithholdingHarness _harness = new();

    [Fact]
    public async Task Handle_ExportsTheLinesOfTheSettlementsOfTheYearOnly()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.Accountant);
        _ = _harness.AddSettlement(1);
        _ = _harness.AddSettlement(2);
        var other = new FatturaFacile.Domain.Ledger.WithholdingSettlement(2025, 12, "EUR");
        _harness.Settlements.Items.Add(other);
        _harness.Lines.Items.Add(new FatturaFacile.Domain.Ledger.WithholdingSettlementLine(other.Id, Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), "FT-0", new DateOnly(2025, 12, 5), "RT01", new FatturaFacile.Domain.Ledger.WithholdingLineAmounts(null, "1040", 1m, 1m, null, 1m, DetailAssumed: false)));

        var file = await Handler().Handle(new ExportWithholdingCertificationQuery(2026), CancellationToken.None);

        var rows = Encoding.UTF8.GetString(file.Content.Span).Split("\r\n", StringSplitOptions.RemoveEmptyEntries);
        Assert.Equal("withholding-certification-2026.csv", file.FileName);
        Assert.Equal(3, rows.Length);
    }

    [Fact]
    public Task Handle_RefusesAMemberWithoutAnAccountingRole()
    {
        _ = _harness.Ledger.AddMembership(TenantRoles.AccountantReadonly);

        return Assert.ThrowsAsync<ForbiddenAccessException>(() => Handler().Handle(new ExportWithholdingCertificationQuery(2026), CancellationToken.None));
    }

    [Fact]
    public Task Handle_RejectsANullRequest() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => Handler().Handle(null!, CancellationToken.None));

    private ExportWithholdingCertificationQueryHandler Handler() => new(_harness.Ledger.Access, _harness.Settlements, _harness.Lines);
}
