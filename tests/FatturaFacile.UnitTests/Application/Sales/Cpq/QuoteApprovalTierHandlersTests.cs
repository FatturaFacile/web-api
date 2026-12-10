// <copyright file="QuoteApprovalTierHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Cpq;

public sealed class QuoteApprovalTierHandlersTests
{
    private readonly CpqHarness _cpq = new();

    private SaveQuoteApprovalTierCommandHandler Saver => new(_cpq.Tiers, _cpq.Gate, _cpq.Sales.Tenants.Object, _cpq.Sales.UnitOfWork.Object);

    private DeleteQuoteApprovalTierCommandHandler Deleter => new(_cpq.Tiers, _cpq.Gate, _cpq.Sales.UnitOfWork.Object);

    [Fact]
    public async Task List_ReturnsTheTiersByLevel()
    {
        _ = _cpq.AddTier(3);
        _ = _cpq.AddTier(1, maxLine: 10m);
        _ = _cpq.AddTier(2);

        var result = await new ListQuoteApprovalTiersQueryHandler(_cpq.Tiers).Handle(new ListQuoteApprovalTiersQuery(), CancellationToken.None);

        Assert.Equal([1, 2, 3], result.Select(t => t.Level));
        Assert.Equal(10m, result[0].MaxLineDiscountPercent);
        await Assert.ThrowsAsync<ArgumentNullException>(() => new ListQuoteApprovalTiersQueryHandler(_cpq.Tiers).Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Save_CreatesATierForTheActiveTenant()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var command = new SaveQuoteApprovalTierCommand
        {
            Level = new Optional<int?>(2),
            Name = new Optional<string?>("Manager"),
            ApproverRole = new Optional<string?>("sales_manager"),
            MaxLineDiscountPercent = new Optional<decimal?>(10m),
            MaxGlobalDiscountPercent = new Optional<decimal?>(15m),
            MinMarginPercent = new Optional<decimal?>(20m),
            IsActive = new Optional<bool?>(false),
        };

        var dto = await Saver.Handle(command, CancellationToken.None);

        var stored = Assert.Single(_cpq.Tiers.Added);
        Assert.Equal(_cpq.Sales.TenantId, stored.TenantId);
        Assert.Equal((2, "Manager", "sales_manager", 10m, 15m, 20m, false), (dto.Level, dto.Name, dto.ApproverRole, dto.MaxLineDiscountPercent, dto.MaxGlobalDiscountPercent, dto.MinMarginPercent, dto.IsActive));
        Assert.Equal(stored.Id, dto.Id);
        _cpq.Sales.UnitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_CreatesATierWithOnlyTheRequiredFields()
    {
        _cpq.Sales.GrantRole(TenantRoles.Admin);
        var command = new SaveQuoteApprovalTierCommand
        {
            Level = new Optional<int?>(1),
            Name = new Optional<string?>("Basic"),
            ApproverRole = new Optional<string?>("admin"),
        };

        var dto = await Saver.Handle(command, CancellationToken.None);

        Assert.Null(dto.MaxLineDiscountPercent);
        Assert.True(dto.IsActive);
    }

    [Fact]
    public async Task Save_UpdatesOnlyTheSuppliedFields()
    {
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var tier = _cpq.AddTier(1, maxLine: 10m, maxGlobal: 20m, minMargin: 30m);

        _ = await Saver.Handle(new SaveQuoteApprovalTierCommand(tier.Id) { Name = new Optional<string?>("Renamed") }, CancellationToken.None);
        _ = await Saver.Handle(new SaveQuoteApprovalTierCommand(tier.Id) { MinMarginPercent = new Optional<decimal?>(null) }, CancellationToken.None);
        _ = await Saver.Handle(new SaveQuoteApprovalTierCommand(tier.Id) { Level = new Optional<int?>(4), ApproverRole = new Optional<string?>("admin") }, CancellationToken.None);
        _ = await Saver.Handle(new SaveQuoteApprovalTierCommand(tier.Id) { IsActive = new Optional<bool?>(null) }, CancellationToken.None);
        _ = await Saver.Handle(new SaveQuoteApprovalTierCommand(tier.Id) { IsActive = new Optional<bool?>(false) }, CancellationToken.None);

        Assert.Equal("Renamed", tier.Name);
        Assert.Equal(4, tier.Level);
        Assert.Equal("admin", tier.ApproverRole);
        Assert.Equal(10m, tier.MaxLineDiscountPercent);
        Assert.Equal(20m, tier.MaxGlobalDiscountPercent);
        Assert.Null(tier.MinMarginPercent);
        Assert.False(tier.IsActive);
        Assert.Equal(5, _cpq.Tiers.Updated.Count);
    }

    [Fact]
    public async Task Save_RefusesRolesThatDoNotConfigureTheLadderAndUnknownTiers()
    {
        var command = new SaveQuoteApprovalTierCommand
        {
            Level = new Optional<int?>(1),
            Name = new Optional<string?>("A"),
            ApproverRole = new Optional<string?>("r"),
        };

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Saver.Handle(command, CancellationToken.None));
        _cpq.Sales.GrantRole(SalesManagerGuard.SalesManagerRole);
        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Saver.Handle(command, CancellationToken.None));
        _cpq.Sales.Memberships.Items.Clear();
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Saver.Handle(new SaveQuoteApprovalTierCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Saver.Handle(null!, CancellationToken.None));
        Assert.Empty(_cpq.Tiers.Added);
    }

    [Fact]
    public async Task Delete_RemovesATierForAnOwnerOnly()
    {
        var tier = _cpq.AddTier(1);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() => Deleter.Handle(new DeleteQuoteApprovalTierCommand(tier.Id), CancellationToken.None));
        _cpq.Sales.GrantRole(TenantRoles.Owner);
        var deleted = await Deleter.Handle(new DeleteQuoteApprovalTierCommand(tier.Id), CancellationToken.None);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => Deleter.Handle(new DeleteQuoteApprovalTierCommand(tier.Id), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Deleter.Handle(null!, CancellationToken.None));

        Assert.True(deleted);
        Assert.Empty(_cpq.Tiers.Items);
    }

    [Fact]
    public async Task Gate_KnowsTheRoleOfTheCurrentUserAndLockedQuotes()
    {
        var anonymous = new QuoteRoleGate(_cpq.Sales.Memberships, new Mock<FatturaFacile.Application.Abstractions.ICurrentUserService>().Object, _cpq.Sales.Tenants.Object);
        _cpq.Sales.GrantRole(TenantRoles.Accountant);

        Assert.Null(await anonymous.CurrentRoleAsync(CancellationToken.None));
        Assert.Equal(TenantRoles.Accountant, await _cpq.Gate.CurrentRoleAsync(CancellationToken.None));
        Assert.Contains(TenantRoles.Admin, QuoteRoleGate.TierManagerRoles);
        Assert.Contains(SalesManagerGuard.SalesManagerRole, QuoteRoleGate.ApproverRoles);
        QuoteRoleGate.EnsureUpdatable(_cpq.Sales.AddQuote(status: QuoteStatus.Sent));
        Assert.Throws<ForbiddenAccessException>(() => QuoteRoleGate.EnsureUpdatable(_cpq.Sales.AddQuote("QT-2", QuoteStatus.Accepted)));
        Assert.Throws<ArgumentNullException>(() => QuoteRoleGate.EnsureUpdatable(null!));
    }

    [Fact]
    public void Dto_MapsATier()
    {
        var tier = _cpq.AddTier(2, maxLine: 5m);
        var dto = QuoteApprovalTierDto.From(tier);

        Assert.Equal(tier.Id, dto.Id);
        Assert.Equal(5m, dto.MaxLineDiscountPercent);
        Assert.Throws<ArgumentNullException>(() => QuoteApprovalTierDto.From(null!));
    }

    [Fact]
    public async Task Validator_RequiresTheFieldsOnCreation()
    {
        var validator = new SaveQuoteApprovalTierCommandValidator(_cpq.Tiers);

        var result = await validator.ValidateAsync(new SaveQuoteApprovalTierCommand());

        Assert.Equal(["level", "name", "approver_role"], result.Errors.Select(e => e.PropertyName));
    }

    [Fact]
    public async Task Validator_ChecksRangesLengthsAndTheLevelUniqueness()
    {
        var existing = _cpq.AddTier(5);
        var validator = new SaveQuoteApprovalTierCommandValidator(_cpq.Tiers);

        var tooLow = await validator.ValidateAsync(Command(level: 0));
        var tooHigh = await validator.ValidateAsync(Command(level: 21));
        var taken = await validator.ValidateAsync(Command(level: 5));
        var sameTier = await validator.ValidateAsync(Command(level: 5) with { Id = existing.Id });
        var otherTier = await validator.ValidateAsync(Command(level: 5) with { Id = Guid.NewGuid() });
        var longText = await validator.ValidateAsync(Command(level: 6, name: new string('n', 101), role: new string('r', 51)));
        var percents = await validator.ValidateAsync(Command(level: 6) with
        {
            MaxLineDiscountPercent = new Optional<decimal?>(101m),
            MaxGlobalDiscountPercent = new Optional<decimal?>(-1m),
            MinMarginPercent = new Optional<decimal?>(-101m),
        });
        var validPercents = await validator.ValidateAsync(Command(level: 6) with
        {
            MaxLineDiscountPercent = new Optional<decimal?>(100m),
            MaxGlobalDiscountPercent = new Optional<decimal?>(0m),
            MinMarginPercent = new Optional<decimal?>(-100m),
        });
        var partialUpdate = await validator.ValidateAsync(new SaveQuoteApprovalTierCommand(existing.Id) { Name = new Optional<string?>("Only name") });

        Assert.Contains("level", tooLow.Errors.Select(e => e.PropertyName));
        Assert.Contains("level", tooHigh.Errors.Select(e => e.PropertyName));
        Assert.Equal("The level has already been taken.", Assert.Single(taken.Errors).ErrorMessage);
        Assert.True(sameTier.IsValid);
        Assert.False(otherTier.IsValid);
        Assert.Equal(["name", "approver_role"], longText.Errors.Select(e => e.PropertyName));
        Assert.Equal(["max_line_discount_percent", "max_global_discount_percent", "min_margin_percent"], percents.Errors.Select(e => e.PropertyName));
        Assert.True(validPercents.IsValid);
        Assert.True(partialUpdate.IsValid);
    }

    private static SaveQuoteApprovalTierCommand Command(int level, string name = "Name", string role = "role") => new()
    {
        Level = new Optional<int?>(level),
        Name = new Optional<string?>(name),
        ApproverRole = new Optional<string?>(role),
    };
}
