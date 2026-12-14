// <copyright file="PricingPromotionHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Promotions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Pricing;

public sealed class PricingPromotionHandlerTests
{
    private static readonly Guid Tenant = Guid.NewGuid();
    private readonly InMemoryRepository<Promotion> _promotions = new();
    private readonly Mock<ITenantProvider> _tenants = new();
    private readonly Mock<IUnitOfWork> _unitOfWork = new();

    public PricingPromotionHandlerTests()
    {
        _ = _tenants.SetupGet(t => t.TenantId).Returns(Tenant);
    }

    [Fact]
    public async Task Save_WithoutId_CreatesThePromotion()
    {
        var command = new SavePromotionCommand
        {
            Code = Set<string?>("SUMMER"),
            Name = Set<string?>("Summer sale"),
            Type = Set<string?>("BUY_X_GET_Y"),
            Rules = Set<JsonElement?>(Json(/*lang=json,strict*/ """{"buy_qty":3,"pay_qty":2,"custom":"kept"}""")),
            ValidFrom = Set<DateOnly?>(new DateOnly(2026, 6, 1)),
            ValidTo = Set<DateOnly?>(new DateOnly(2026, 8, 31)),
            IsStackable = Set<bool?>(true),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        var promotion = Assert.Single(_promotions.Added);
        Assert.Equal((Tenant, "SUMMER", "Summer sale", "BUY_X_GET_Y"), (promotion.TenantId, promotion.Code, promotion.Name, promotion.Type));
        Assert.Equal((true, true), (dto.IsStackable, dto.IsActive));
        Assert.Equal((new DateTime(2026, 6, 1, 0, 0, 0, DateTimeKind.Utc), new DateTime(2026, 8, 31, 0, 0, 0, DateTimeKind.Utc)), (dto.ValidFrom, dto.ValidTo));
        Assert.Equal(("kept", 3), (dto.Rules.GetProperty("custom").GetString(), dto.Rules.GetProperty("buy_qty").GetInt32()));
        _unitOfWork.Verify(u => u.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task Save_WithoutId_UsesTheDefaults()
    {
        var command = new SavePromotionCommand
        {
            Code = Set<string?>("C"),
            Name = Set<string?>("N"),
            Type = Set<string?>("CART_VALUE_TIER"),
            Rules = Set<JsonElement?>(Json("{}")),
        };

        var dto = await SaveHandler().Handle(command, CancellationToken.None);

        Assert.Equal((false, true, null, null), (dto.IsStackable, dto.IsActive, dto.ValidFrom, dto.ValidTo));
    }

    [Fact]
    public async Task Save_WithAnId_ChangesTheSuppliedFieldsOnly()
    {
        var promotion = AddPromotion();

        var renamed = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { Code = Set<string?>("NEW"), Name = Set<string?>("Renamed") }, CancellationToken.None);
        var retyped = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { Type = Set<string?>("FREE_GIFT") }, CancellationToken.None);
        var rewritten = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { Rules = Set<JsonElement?>(Json(/*lang=json,strict*/ """{"gift_quantity":2}""")) }, CancellationToken.None);
        var windowed = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { ValidFrom = Set<DateOnly?>(new DateOnly(2026, 1, 1)) }, CancellationToken.None);
        var closed = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2026, 12, 31)) }, CancellationToken.None);
        var flagged = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { IsActive = Set<bool?>(false) }, CancellationToken.None);
        var stacked = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { IsStackable = Set<bool?>(true) }, CancellationToken.None);
        var cleared = await SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { ValidFrom = Set<DateOnly?>(null), ValidTo = Set<DateOnly?>(null) }, CancellationToken.None);

        Assert.Equal(("NEW", "Renamed"), (renamed.Code, renamed.Name));
        Assert.Equal(("FREE_GIFT", 3), (retyped.Type, retyped.Rules.GetProperty("buy_qty").GetInt32()));
        Assert.Equal(("FREE_GIFT", 2), (rewritten.Type, rewritten.Rules.GetProperty("gift_quantity").GetInt32()));
        Assert.Equal(new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc), windowed.ValidFrom);
        Assert.Equal(new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc), closed.ValidTo);
        Assert.Equal((false, false), (flagged.IsActive, flagged.IsStackable));
        Assert.Equal((false, true), (stacked.IsActive, stacked.IsStackable));
        Assert.Equal((null, null), (cleared.ValidFrom, cleared.ValidTo));
        Assert.Equal(8, _promotions.Updated.Count);
    }

    [Fact]
    public async Task Save_WithAWindowThatEndsBeforeItStarts_Fails()
    {
        var promotion = AddPromotion();
        promotion.SetValidity(new DateOnly(2026, 6, 1), null);

        var error = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => SaveHandler().Handle(new SavePromotionCommand(promotion.Id) { ValidTo = Set<DateOnly?>(new DateOnly(2026, 5, 1)) }, CancellationToken.None));

        Assert.Equal(Promotion.InvalidValidityCode, error.Code);
    }

    [Fact]
    public async Task Save_WithAnUnknownId_Fails()
    {
        var error = await Assert.ThrowsAsync<EntityNotFoundException>(() => SaveHandler().Handle(new SavePromotionCommand(Guid.NewGuid()), CancellationToken.None));

        Assert.Equal(PricingErrors.PromotionNotFound, error.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => SaveHandler().Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Get_ReturnsThePromotion_OrFails()
    {
        var promotion = AddPromotion();
        var handler = new GetPromotionQueryHandler(_promotions);

        var dto = await handler.Handle(new GetPromotionQuery(promotion.Id), CancellationToken.None);

        Assert.Equal((promotion.Id, "SUMMER"), (dto.Id, dto.Code));
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetPromotionQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Delete_RemovesThePromotion_OrFails()
    {
        var promotion = AddPromotion();
        var handler = new DeletePromotionCommandHandler(_promotions, _unitOfWork.Object);

        _ = await handler.Handle(new DeletePromotionCommand(promotion.Id), CancellationToken.None);

        Assert.Empty(_promotions.Items);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeletePromotionCommand(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task List_FiltersByTypeAndTheActiveFlag()
    {
        var tier = AddPromotion("TIER", "CART_VALUE_TIER");
        var off = AddPromotion("OFF", "BUY_X_GET_Y");
        off.SetFlags(false, false);
        var handler = new ListPromotionsQueryHandler(_promotions, new GridQuery(new FakeQueryExecutor()));

        var all = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, null), CancellationToken.None);
        var byType = await handler.Handle(new ListPromotionsQuery(new GridRequest(), "CART_VALUE_TIER", null), CancellationToken.None);
        var active = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, "1"), CancellationToken.None);
        var activeWord = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, "true"), CancellationToken.None);
        var inactive = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, "0"), CancellationToken.None);
        var inactiveWord = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, "false"), CancellationToken.None);
        var unknown = await handler.Handle(new ListPromotionsQuery(new GridRequest(), null, "maybe"), CancellationToken.None);
        var values = await handler.Handle(new ListPromotionsQuery(new GridRequest { ValuesColumn = "type" }, null, null), CancellationToken.None);

        Assert.Equal(2, all.Page!.Total);
        Assert.Equal(tier.Id, Assert.Single(byType.Page!.Items).Id);
        Assert.Equal(tier.Id, Assert.Single(active.Page!.Items).Id);
        Assert.Equal(tier.Id, Assert.Single(activeWord.Page!.Items).Id);
        Assert.Equal(off.Id, Assert.Single(inactive.Page!.Items).Id);
        Assert.Equal(off.Id, Assert.Single(inactiveWord.Page!.Items).Id);
        Assert.Empty(unknown.Page!.Items);
        Assert.True(values.IsValues);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    private static Optional<T> Set<T>(T value) => new(value);

    private static JsonElement Json(string text)
    {
        using var document = JsonDocument.Parse(text);
        return document.RootElement.Clone();
    }

    private Promotion AddPromotion(string code = "SUMMER", string type = "BUY_X_GET_Y")
    {
        var promotion = new Promotion(code, "Summer", type, /*lang=json,strict*/ """{"buy_qty":3,"pay_qty":2}""");
        promotion.AssignTenant(Tenant);
        _promotions.Items.Add(promotion);
        return promotion;
    }

    private SavePromotionCommandHandler SaveHandler() => new(_promotions, _tenants.Object, _unitOfWork.Object);
}
