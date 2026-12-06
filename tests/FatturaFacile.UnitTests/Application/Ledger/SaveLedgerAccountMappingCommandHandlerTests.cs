// <copyright file="SaveLedgerAccountMappingCommandHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Ledger.Mappings;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Ledger;

public sealed class SaveLedgerAccountMappingCommandHandlerTests
{
    private readonly LedgerHarness _harness = new();

    [Fact]
    public Task Handle_NullRequest_Throws() =>
        Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Handle_CreatesAMappingWithTheDefaults()
    {
        var source = _harness.AddAccount("1000");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "22.02", TargetStandard = "it_general_ledger", TargetAccountName = "Cassa" },
            CancellationToken.None);

        Assert.Equal(source.Id, dto.SourceAccountId);
        Assert.Equal("1000", dto.SourceAccountCode);
        Assert.Equal(SaveLedgerAccountMappingCommandHandler.CustomStandard, dto.SourceStandard);
        Assert.Equal(MappingTypes.Direct, dto.MappingType);
        Assert.True(dto.IsBidirectional);
        Assert.True(dto.IsActive);
        Assert.Equal(100m, dto.AllocationPercentage);
        Assert.Equal(_harness.CompanyId, dto.CompanyId);
        _harness.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Handle_TakesTheStandardsAndTheTargetFieldsFromTheAccounts()
    {
        var source = _harness.AddAccount("1000");
        source.SetTemplateCode("ch_kmu_pme");
        var target = _harness.AddAccount("22.02");
        target.SetTemplateCode("it_general_ledger");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountId = target.Id },
            CancellationToken.None);

        Assert.Equal("ch_kmu_pme", dto.SourceStandard);
        Assert.Equal("it_general_ledger", dto.TargetStandard);
        Assert.Equal("22.02", dto.TargetAccountCode);
        Assert.Equal(target.Name, dto.TargetAccountName);
        Assert.Equal(target.Id, dto.TargetAccountId);
    }

    [Fact]
    public async Task Handle_AppliesTheGivenFieldsOverTheDefaults()
    {
        var source = _harness.AddAccount("1000");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand
            {
                SourceAccountId = source.Id,
                SourceStandard = "a",
                TargetStandard = "b",
                TargetAccountCode = "c",
                TargetAccountName = "d",
                MappingType = MappingTypes.Split,
                IsBidirectional = false,
                AllocationPercentage = 40m,
                Notes = "n",
                IsActive = false,
            },
            CancellationToken.None);

        Assert.Equal("a", dto.SourceStandard);
        Assert.Equal(MappingTypes.Split, dto.MappingType);
        Assert.False(dto.IsBidirectional);
        Assert.Equal(40m, dto.AllocationPercentage);
        Assert.Equal("n", dto.Notes);
        Assert.False(dto.IsActive);
    }

    [Fact]
    public async Task Handle_UsesTheTargetCodeAsTheNameWhenNoNameIsKnown()
    {
        var source = _harness.AddAccount("1000");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "22.02", TargetStandard = "x" },
            CancellationToken.None);

        Assert.Equal("22.02", dto.TargetAccountName);
    }

    [Fact]
    public Task Handle_RejectsAnUnknownSource() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountMappingCommand { SourceAccountId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public Task Handle_RejectsAMissingSource() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() => CreateHandler().Handle(new SaveLedgerAccountMappingCommand(), CancellationToken.None));

    [Fact]
    public async Task Handle_RejectsAnUnknownTarget()
    {
        var source = _harness.AddAccount("1000");

        await Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountId = Guid.NewGuid() }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsAMappingToItself()
    {
        var source = _harness.AddAccount("1000");

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountId = source.Id }, CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsADuplicateMapping()
    {
        var source = _harness.AddAccount("1000");
        _ = _harness.AddMapping(source, "22.02", targetStandard: "it_general_ledger");

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(
                new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "22.02", TargetStandard = "it_general_ledger" },
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_RejectsAnAllocationAbove100Percent()
    {
        var source = _harness.AddAccount("1000");
        var existing = _harness.AddMapping(source, "a");
        existing.Apply(new LedgerAccountMappingValues(source.Id, null, "ch_kmu_pme", "it_general_ledger", "a", "A", MappingTypes.Split, IsBidirectional: true, 70m, null, IsActive: true));

        await Assert.ThrowsAsync<RequestValidationException>(() =>
            CreateHandler().Handle(
                new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "b", TargetStandard = "it_general_ledger", AllocationPercentage = 40m },
                CancellationToken.None));
    }

    [Fact]
    public async Task Handle_IgnoresTheAllocationOfAnInactiveMapping()
    {
        var source = _harness.AddAccount("1000");
        _ = _harness.AddMapping(source, "a");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "b", TargetStandard = "it_general_ledger", IsActive = false },
            CancellationToken.None);

        Assert.False(dto.IsActive);
    }

    [Fact]
    public async Task Handle_ReplacesAnExistingMapping()
    {
        var source = _harness.AddAccount("1000");
        var mapping = _harness.AddMapping(source, "a");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand
            {
                Id = mapping.Id,
                SourceAccountId = source.Id,
                TargetAccountCode = "a",
                TargetStandard = "it_general_ledger",
                TargetAccountName = "Renamed",
            },
            CancellationToken.None);

        Assert.Equal(mapping.Id, dto.Id);
        Assert.Equal("Renamed", mapping.TargetAccountName);
        Assert.Single(_harness.Mappings.Items);
        Assert.Empty(_harness.Mappings.Added);
    }

    [Fact]
    public Task Handle_RejectsAnUnknownMappingOnUpdate() =>
        Assert.ThrowsAsync<EntityNotFoundException>(() =>
            CreateHandler().Handle(new SaveLedgerAccountMappingCommand { Id = Guid.NewGuid(), SourceAccountId = Guid.NewGuid() }, CancellationToken.None));

    [Fact]
    public async Task Handle_FallsBackToTheCompanyOfTheSource()
    {
        _harness.Companies.SetupGet(c => c.ActiveCompanyId).Returns((Guid?)null);
        var source = _harness.AddAccount("1000");

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "a", TargetStandard = "x" },
            CancellationToken.None);

        Assert.Equal(source.CompanyId, dto.CompanyId);
    }

    [Fact]
    public async Task Handle_LeavesTheCompanyEmptyWhenNoneIsKnown()
    {
        _harness.Companies.SetupGet(c => c.ActiveCompanyId).Returns((Guid?)null);
        var source = _harness.AddAccount("1000");
        source.AssignCompany(null);

        var dto = await CreateHandler().Handle(
            new SaveLedgerAccountMappingCommand { SourceAccountId = source.Id, TargetAccountCode = "a", TargetStandard = "x" },
            CancellationToken.None);

        Assert.Null(dto.CompanyId);
    }

    private SaveLedgerAccountMappingCommandHandler CreateHandler() =>
        new(_harness.Mappings, _harness.Accounts, _harness.Companies.Object, _harness.UnitOfWork.Object);
}
