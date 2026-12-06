// <copyright file="LedgerAccountPresenterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class LedgerAccountPresenterTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public void ToDto_MapsAnAccount()
    {
        var parent = _harness.AddAccount("1");
        var account = _harness.AddAccount("10", parent);
        account.Describe("Desc");

        var dto = LedgerAccountPresenter.ToDto(account, LedgerReferenceCodes.Empty);

        Assert.Equal(account.Id, dto.Id);
        Assert.Equal(dto.Name, dto.AccountName);
        Assert.Equal("1/10", dto.HierarchyPath);
        Assert.Equal(parent.Id, dto.ParentAccountId);
        Assert.Equal("Desc", dto.Description);
        Assert.Null(dto.OutgoingMappings);
        Assert.Null(dto.IncomingMappings);
    }

    [Fact]
    public void ToDto_FallsBackToTheCodeWhenThePathIsMissing()
    {
        var account = _harness.AddAccount("10");
        typeof(FatturaFacile.Domain.Ledger.LedgerAccount).GetProperty(nameof(FatturaFacile.Domain.Ledger.LedgerAccount.HierarchyPath))!.SetValue(account, null);

        Assert.Equal("10", LedgerAccountPresenter.ToDto(account, LedgerReferenceCodes.Empty).HierarchyPath);
    }

    [Fact]
    public void ToDto_ResolvesTheReferenceCodes()
    {
        var vat = Guid.NewGuid();
        var cost = Guid.NewGuid();
        var account = _harness.AddAccount("10");
        account.SetVatCode(vat);
        account.SetDefaultCostCenter(cost);
        var codes = new LedgerReferenceCodes(new Dictionary<Guid, string> { [vat] = "V8" }, new Dictionary<Guid, string> { [cost] = "CC1" });

        var dto = LedgerAccountPresenter.ToDto(account, codes, [], []);

        Assert.Equal("V8", dto.VatCode);
        Assert.Equal("CC1", dto.DefaultCostCenterCode);
        Assert.Empty(dto.OutgoingMappings!);
        Assert.Empty(dto.IncomingMappings!);
    }

    [Fact]
    public void ToDto_MapsAMappingWithAndWithoutItsSource()
    {
        var source = _harness.AddAccount("1000");
        var mapping = _harness.AddMapping(source);

        var withSource = LedgerAccountPresenter.ToDto(mapping, source);
        var withoutSource = LedgerAccountPresenter.ToDto(mapping);

        Assert.Equal("1000", withSource.SourceAccountCode);
        Assert.Null(withoutSource.SourceAccountCode);
        Assert.Equal(mapping.TargetAccountCode, withoutSource.TargetAccountCode);
    }

    [Fact]
    public void ToDto_RejectsNulls()
    {
        Assert.Throws<ArgumentNullException>(() => LedgerAccountPresenter.ToDto(null!, LedgerReferenceCodes.Empty));
        Assert.Throws<ArgumentNullException>(() => LedgerAccountPresenter.ToDto(_harness.AddAccount("1"), null!));
        Assert.Throws<ArgumentNullException>(() => LedgerAccountPresenter.ToDto(null!));
    }

    [Fact]
    public async Task CodesForAsync_SkipsTheLookupWhenNoReferenceIsUsed()
    {
        var codes = await _harness.Presenter.CodesForAsync([_harness.AddAccount("1")], CancellationToken.None);

        Assert.Same(LedgerReferenceCodes.Empty, codes);
        _harness.References.Verify(
            r => r.CodesAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()),
            Times.Never);
    }

    [Fact]
    public async Task CodesForAsync_LooksUpTheDistinctReferences()
    {
        var vat = Guid.NewGuid();
        var first = _harness.AddAccount("1");
        first.SetVatCode(vat);
        var second = _harness.AddAccount("2");
        second.SetVatCode(vat);

        _ = await _harness.Presenter.CodesForAsync([first, second], CancellationToken.None);

        _harness.References.Verify(
            r => r.CodesAsync(It.Is<IReadOnlyCollection<Guid>>(v => v.Count == 1), It.Is<IReadOnlyCollection<Guid>>(c => c.Count == 0), It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task PresentAsync_BuildsTheDto()
    {
        var account = _harness.AddAccount("1");

        var dto = await _harness.Presenter.PresentAsync(account, CancellationToken.None);

        Assert.Equal("1", dto.AccountCode);
    }

    [Fact]
    public async Task Methods_RejectNulls()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Presenter.CodesForAsync(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Presenter.PresentAsync(null!, CancellationToken.None));
    }
}
