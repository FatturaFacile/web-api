// <copyright file="ItalianVatGoodsHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Goods;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatGoodsHandlerTests
{
    private static readonly DateOnly Day = new(2026, 2, 10);

    private readonly ItalianVatHarness _harness = new();

    private readonly Contact _contact = new(ContactTypes.Customer, "IT");

    public ItalianVatGoodsHandlerTests()
    {
        _harness.Contacts.Items.Add(_contact);
    }

    private RecordItalianVatGoodsMovementCommandHandler Record =>
        new(_harness.Provider, _harness.Contacts, _harness.Goods, _harness.Numbering, _harness.UnitOfWork.Object, _harness.Mapper);

    [Fact]
    public async Task Record_NumbersAndDefaultsTheMovement()
    {
        var first = await Record.Handle(Movement("received", 5.0005m), CancellationToken.None);
        var second = await Record.Handle(Movement("sold", 5m) with { Value = 1.005m, Notes = "n", DocumentNumber = "D1", DocumentDate = Day }, CancellationToken.None);

        Assert.Equal((1, 2, 2026, "pz"), (first.ProtocolNumber, second.ProtocolNumber, first.Year, first.Unit));
        Assert.Equal((5.001m, 0m, 1.01m), (first.Quantity, first.Value, second.Value));
        Assert.Equal(("D1", Day, "n"), (second.DocumentNumber, second.DocumentDate, second.Notes));
        Assert.Equal(first.SectionId, second.SectionId);
    }

    [Fact]
    public async Task Record_RefusesMoreThanHeld()
    {
        _ = await Record.Handle(Movement("received", 3m), CancellationToken.None);

        var more = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Record.Handle(Movement("returned", 4m), CancellationToken.None));
        var otherUnit = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Record.Handle(Movement("processed", 1m) with { Unit = "kg" }, CancellationToken.None));

        Assert.Equal((ItalianVatRefusals.GoodsInsufficientBalance, ItalianVatRefusals.GoodsInsufficientBalance), (more.Code, otherUnit.Code));
        Assert.Single(_harness.Goods.Items);
    }

    [Fact]
    public async Task Record_RefusesUnknownContactsAndWrongSectionals()
    {
        var sales = _harness.AddSection();

        var contact = await Assert.ThrowsAsync<RequestValidationException>(() => Record.Handle(Movement("received", 1m) with { ContactId = Guid.CreateVersion7() }, CancellationToken.None));
        var section = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Record.Handle(Movement("received", 1m) with { SectionId = sales.Id }, CancellationToken.None));

        Assert.Equal(["contact_id"], contact.Errors.Keys);
        Assert.Equal(ItalianVatRefusals.SectionNotGoodsRegister, section.Code);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Record.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task ListAndBalances_FilterTheMovements()
    {
        _ = await Record.Handle(Movement("received", 5m) with { Value = 50m }, CancellationToken.None);
        _ = await Record.Handle(Movement("returned", 2m) with { Value = 20m, MovementDate = Day.AddDays(5) }, CancellationToken.None);
        var list = new ListItalianVatGoodsMovementsQueryHandler(_harness.Goods, _harness.Mapper);
        var balances = new GetItalianVatGoodsBalancesQueryHandler(_harness.Goods);

        var all = await list.Handle(new(null, null, null), CancellationToken.None);
        var late = await list.Handle(new(_contact.Id, Day.AddDays(1), Day.AddDays(9)), CancellationToken.None);
        var other = await list.Handle(new(Guid.CreateVersion7(), null, null), CancellationToken.None);
        var now = Assert.Single(await balances.Handle(new(null, null, null, null), CancellationToken.None));
        var before = Assert.Single(await balances.Handle(new(_contact.Id, null, null, Day), CancellationToken.None));

        Assert.Equal([1, 2], all.Select(m => m.ProtocolNumber));
        Assert.Equal([2], late.Select(m => m.ProtocolNumber));
        Assert.Empty(other);
        Assert.Equal((_contact.Id, "Bolts", "pz", 3m, 30m), (now.ContactId, now.Description, now.Unit, now.HeldQuantity, now.HeldValue));
        Assert.Equal((5m, 50m), (before.HeldQuantity, before.HeldValue));
        await Assert.ThrowsAsync<ArgumentNullException>(() => list.Handle(null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => balances.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void QueryValidators_RequireAnOrderedPeriod()
    {
        Assert.False(new ListItalianVatGoodsMovementsQueryValidator().Validate(new ListItalianVatGoodsMovementsQuery(null, Day, Day.AddDays(-1))).IsValid);
        Assert.True(new ListItalianVatGoodsMovementsQueryValidator().Validate(new ListItalianVatGoodsMovementsQuery(null, null, Day)).IsValid);
        Assert.False(new GetItalianVatGoodsBalancesQueryValidator().Validate(new GetItalianVatGoodsBalancesQuery(null, Day, Day.AddDays(-1), null)).IsValid);
        Assert.True(new GetItalianVatGoodsBalancesQueryValidator().Validate(new GetItalianVatGoodsBalancesQuery(null, Day, Day, null)).IsValid);
    }

    [Fact]
    public void RecordValidator_NamesTheFields()
    {
        var validator = new RecordItalianVatGoodsMovementCommandValidator();

        var empty = validator.Validate(new RecordItalianVatGoodsMovementCommand());
        var invalid = validator.Validate(Movement("lost", 0m) with
        {
            Description = new string('x', 201),
            Unit = new string('x', 11),
            Value = -1m,
            DocumentNumber = new string('x', 51),
            Notes = new string('x', 2001),
        });

        Assert.Equal(["movement_date", "movement_type", "contact_id", "description", "quantity"], empty.Errors.Select(e => e.PropertyName));
        Assert.Equal(["movement_type", "description", "unit", "quantity", "value", "document_number", "notes"], invalid.Errors.Select(e => e.PropertyName));
        Assert.True(validator.Validate(Movement("received", 1m)).IsValid);
    }

    private RecordItalianVatGoodsMovementCommand Movement(string type, decimal quantity) => new()
    {
        MovementDate = Day,
        MovementType = type,
        ContactId = _contact.Id,
        Description = "Bolts",
        Quantity = quantity,
    };
}
