// <copyright file="SaveLedgerAccountCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger;
using FatturaFacile.Application.Ledger.Accounts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveLedgerAccountCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesARootAccountWithTheDefaults()
    {
        var dto = await CreateHandler().Handle(Create(), CancellationToken.None);

        var account = Assert.Single(_harness.Accounts.Added);
        Assert.Equal("1000", dto.AccountCode);
        Assert.Equal("Cash", dto.Name);
        Assert.Equal(1, dto.Level);
        Assert.True(dto.IsPostable);
        Assert.True(dto.AllowsManualPosting);
        Assert.True(dto.IsActive);
        Assert.Equal(account.Id, dto.Id);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_UsesTheAccountNameBeforeTheNameAndTheCodeLast()
    {
        var withAccountName = await CreateHandler().Handle(Create("1") with { AccountName = Opt.S("Preferred") }, CancellationToken.None);
        var withCodeOnly = await CreateHandler().Handle(Create("2") with { Name = default }, CancellationToken.None);

        Assert.Equal("Preferred", withAccountName.Name);
        Assert.Equal("2", withCodeOnly.Name);
    }

    [Fact]
    public async Task Handle_CreatesAChildUnderAParent()
    {
        var parent = _harness.AddAccount("1");

        var dto = await CreateHandler().Handle(Create("10") with { ParentAccountId = new Optional<Guid?>(parent.Id) }, CancellationToken.None);

        Assert.Equal(parent.Id, dto.ParentAccountId);
        Assert.Equal(2, dto.Level);
        Assert.Equal("1/10", dto.HierarchyPath);
    }

    [Fact]
    public Task Handle_RejectsAMissingParentOnCreate() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(Create("10") with { ParentAccountId = new Optional<Guid?>(Guid.NewGuid()) }, CancellationToken.None));

    [Fact]
    public async Task Handle_AppliesEveryOptionalFieldOnCreate()
    {
        var vat = Guid.NewGuid();
        var cost = Guid.NewGuid();
        var command = Create() with
        {
            Description = Opt.S("Petty cash"),
            AccountClass = Opt.S("detail"),
            Currency = Opt.S("chf"),
            VatCodeId = new Optional<Guid?>(vat),
            DefaultCostCenterId = new Optional<Guid?>(cost),
            OpenItemsEnabled = Opt.B(true),
            AllowedCurrencies = Opt.L("eur", "chf"),
            IsPostable = Opt.B(false),
            AllowsManualPosting = Opt.B(false),
            IsReconciliationAccount = Opt.B(true),
            ReconciliationType = Opt.S("bank"),
            IsCostCenterMandatory = Opt.B(true),
            IsActive = Opt.B(false),
            TemplateCode = Opt.S("ch_kmu_pme"),
            StatutoryCode = Opt.S("OR 959a"),
            ReportingClass = Opt.S(ReportingClasses.All[0]),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.Equal("Petty cash", dto.Description);
        Assert.Equal("detail", dto.AccountClass);
        Assert.Equal("CHF", dto.Currency);
        Assert.Equal(vat, dto.VatCodeId);
        Assert.Equal(cost, dto.DefaultCostCenterId);
        Assert.True(dto.OpenItemsEnabled);
        Assert.Equal(["EUR", "CHF"], dto.AllowedCurrencies);
        Assert.False(dto.IsPostable);
        Assert.False(dto.AllowsManualPosting);
        Assert.True(dto.IsReconciliationAccount);
        Assert.Equal("bank", dto.ReconciliationType);
        Assert.True(dto.IsCostCenterMandatory);
        Assert.False(dto.IsActive);
        Assert.Equal("ch_kmu_pme", dto.TemplateCode);
        Assert.Equal("OR 959a", dto.StatutoryCode);
        Assert.Equal(ReportingClasses.All[0], dto.ReportingClass);
    }

    [Fact]
    public async Task Handle_SyncsTheFlagThatWasNotSent()
    {
        var onlyPostable = await CreateHandler().Handle(Create("1") with { IsPostable = Opt.B(false) }, CancellationToken.None);
        var onlyManual = await CreateHandler().Handle(Create("2") with { AllowsManualPosting = Opt.B(false) }, CancellationToken.None);

        Assert.False(onlyPostable.AllowsManualPosting);
        Assert.False(onlyManual.IsPostable);
    }

    [Fact]
    public async Task Handle_NullBooleansTakeTheColumnDefaults()
    {
        var command = Create() with
        {
            OpenItemsEnabled = Opt.B(null),
            IsCostCenterMandatory = Opt.B(null),
            IsActive = Opt.B(null),
            IsReconciliationAccount = Opt.B(null),
            IsPostable = Opt.B(null),
        };

        var dto = await CreateHandler().Handle(command, CancellationToken.None);

        Assert.False(dto.OpenItemsEnabled);
        Assert.False(dto.IsCostCenterMandatory);
        Assert.True(dto.IsActive);
        Assert.False(dto.IsReconciliationAccount);
        Assert.True(dto.IsPostable);
    }

    [Fact]
    public async Task Handle_UpdatesOnlyTheFieldsThatWereSent()
    {
        var account = _harness.AddAccount("1000");
        account.Describe("Keep me");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountCommand(account.Id)
            {
                AccountCode = Opt.S("1000"),
                AccountType = Opt.S(LedgerAccountTypes.Asset),
                NormalBalance = Opt.S(NormalBalances.Debit),
                Name = Opt.S("Renamed"),
            },
            CancellationToken.None);

        Assert.Equal("Renamed", dto.Name);
        Assert.Equal("Keep me", dto.Description);
    }

    [Fact]
    public async Task Handle_KeepsTheNameWhenOnlyOtherFieldsAreSent()
    {
        var account = _harness.AddAccount("1000");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountCommand(account.Id) { IsActive = Opt.B(false) },
            CancellationToken.None);

        Assert.Equal("Account 1000", dto.Name);
        Assert.False(dto.IsActive);
    }

    [Fact]
    public Task Handle_RejectsAnUnknownAccountOnUpdate() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(Create(id: Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Handle_LocksTheTypeOfAnAccountWithPostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<ConflictException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountCommand(account.Id) { AccountType = Opt.S(LedgerAccountTypes.Liability) }, CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountTypeLocked, error.Code);
    }

    [Fact]
    public async Task Handle_LocksTheNormalBalanceOfAnAccountWithPostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<ConflictException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountCommand(account.Id) { NormalBalance = Opt.S(NormalBalances.Credit) }, CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountTypeLocked, error.Code);
    }

    [Fact]
    public async Task Handle_LocksTheCodeOfAnAccountWithPostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var error = await Assert.ThrowsAsync<ConflictException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountCommand(account.Id) { AccountCode = Opt.S("1001") }, CancellationToken.None));

        Assert.Equal(LedgerErrors.AccountCodeLocked, error.Code);
    }

    [Fact]
    public async Task Handle_AllowsUnchangedLockedFieldsOnAnAccountWithPostings()
    {
        var account = _harness.AddAccount("1000");
        _harness.Postings.Setup(p => p.HasPostingsAsync(account.Id, It.IsAny<CancellationToken>())).ReturnsAsync(true);

        var dto = await CreateHandler().Handle(Create("1000", account.Id), CancellationToken.None);

        Assert.Equal("1000", dto.AccountCode);
    }

    [Fact]
    public async Task Handle_RejectsAParentThatCreatesACycle()
    {
        var root = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", root);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountCommand(root.Id) { ParentAccountId = new Optional<Guid?>(child.Id) }, CancellationToken.None));

        Assert.Contains(LedgerErrors.ParentField, error.Errors.Keys);
    }

    [Fact]
    public async Task Handle_ReparentsAndRefreshesTheSubtreeWhenTheCodeChanges()
    {
        var root = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", root);

        _ = await CreateHandler().Handle(new SaveLedgerAccountCommand(root.Id) { AccountCode = Opt.S("9") }, CancellationToken.None);

        Assert.Equal("9", root.HierarchyPath);
        Assert.Equal("9/10", child.HierarchyPath);
    }

    [Fact]
    public async Task Handle_MovesAnAccountToTheTopLevelWhenTheParentIsNull()
    {
        var root = _harness.AddAccount("1");
        var child = _harness.AddAccount("10", root);

        var dto = await CreateHandler().Handle(new SaveLedgerAccountCommand(child.Id) { ParentAccountId = new Optional<Guid?>(null) }, CancellationToken.None);

        Assert.Null(dto.ParentAccountId);
        Assert.Equal(1, dto.Level);
    }

    [Fact]
    public async Task Handle_PlacesTheAccountUnderANewParent()
    {
        var first = _harness.AddAccount("1");
        var second = _harness.AddAccount("2");
        var child = _harness.AddAccount("10", first);

        var dto = await CreateHandler().Handle(new SaveLedgerAccountCommand(child.Id) { ParentAccountId = new Optional<Guid?>(second.Id) }, CancellationToken.None);

        Assert.Equal(second.Id, dto.ParentAccountId);
        Assert.Equal("2/10", dto.HierarchyPath);
    }

    [Fact]
    public async Task Handle_PresentsTheCodesOfTheReferences()
    {
        var vat = Guid.NewGuid();
        _harness.References
            .Setup(r => r.CodesAsync(It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<IReadOnlyCollection<Guid>>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new LedgerReferenceCodes(new Dictionary<Guid, string> { [vat] = "VAT8" }, new Dictionary<Guid, string>()));

        var dto = await CreateHandler().Handle(Create() with { VatCodeId = new Optional<Guid?>(vat) }, CancellationToken.None);

        Assert.Equal("VAT8", dto.VatCode);
    }

    private static SaveLedgerAccountCommand Create(string code = "1000", Guid? id = null) => new(id)
    {
        AccountCode = Opt.S(code),
        Name = Opt.S("Cash"),
        AccountType = Opt.S(LedgerAccountTypes.Asset),
        NormalBalance = Opt.S(NormalBalances.Debit),
    };

    private SaveLedgerAccountCommandHandler CreateHandler() =>
        new(_harness.Accounts, _harness.Postings.Object, _harness.UnitOfWork.Object, _harness.Presenter);
}
