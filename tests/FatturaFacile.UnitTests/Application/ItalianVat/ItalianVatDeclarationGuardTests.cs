// <copyright file="ItalianVatDeclarationGuardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Plafond;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatDeclarationGuardTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    private readonly ItalianVatHarness _harness = new();

    private readonly InMemoryRepository<DeclarationOfIntent> _declarations = new();

    private readonly Contact _contact = new(ContactTypes.Customer, "IT");

    private ItalianVatPlafondGuard Guard => new(_declarations);

    private GetItalianVatPlafondMonitorQueryHandler Monitor => new(_declarations, _harness.Contacts, _harness.Clock.Object);

    private RevokeItalianVatDeclarationCommandHandler Revoke => new(_declarations, _harness.Clock.Object, _harness.UnitOfWork.Object);

    [Fact]
    public async Task Check_PicksTheFirstDeclarationWithEnoughPlafond()
    {
        _ = Add(100m, new DateOnly(2026, 1, 1));
        var large = Add(1000m, new DateOnly(2026, 2, 1));
        var handler = new CheckItalianVatPlafondQueryHandler(Guard);

        var result = await handler.Handle(new(_contact.Id, Day, 400.005m, null), CancellationToken.None);

        Assert.Equal((true, null, large.Id), (result.Covered, result.ErrorCode, result.DeclarationId));
        Assert.Equal((1000m, 0m, 1000m, 400.01m, 599.99m), (result.Plafond, result.Consumed, result.Residual, result.Requested, result.ResidualAfter));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Check_RefusesWhenThePlafondIsTooSmall()
    {
        var small = Add(100m, new DateOnly(2026, 1, 1));
        _ = Add(1000m, new DateOnly(2026, 2, 1));

        var result = await Guard.AssessAsync(_contact.Id, Day, 400m, small.Id, CancellationToken.None);

        Assert.Equal((false, "plafond_exceeded", small.Id, -300m), (result.Covered, result.ErrorCode, result.DeclarationId, result.ResidualAfter));
    }

    [Fact]
    public async Task Check_ExplainsTheRefusal()
    {
        async Task<string?> CodeAsync(DateOnly day) => (await Guard.AssessAsync(_contact.Id, day, 1m, null, CancellationToken.None)).ErrorCode;
        Assert.Equal("plafond_no_declaration", await CodeAsync(Day));
        var declaration = Add(100m, new DateOnly(2026, 2, 1), new DateOnly(2026, 4, 30));

        Assert.Equal("declaration_expired", await CodeAsync(new DateOnly(2026, 6, 1)));
        Assert.Equal("declaration_not_yet_valid", await CodeAsync(new DateOnly(2026, 1, 1)));
        _ = Add(100m, new DateOnly(2026, 8, 1), new DateOnly(2026, 9, 30));
        Assert.Equal("plafond_no_declaration", await CodeAsync(new DateOnly(2026, 6, 1)));
        declaration.Revoke(DateTime.UtcNow, null);
        Assert.Equal("declaration_revoked", await CodeAsync(Day));
    }

    [Fact]
    public async Task Monitor_ClassifiesTheDeclarations()
    {
        _harness.Contacts.Items.Add(_contact);
        var active = Add(100m, new DateOnly(2026, 1, 1));
        var warning = Add(100m, new DateOnly(2026, 1, 2));
        warning.Consume(80m);
        var exhausted = Add(100m, new DateOnly(2026, 1, 3));
        exhausted.Consume(100m);
        var expired = Add(100m, new DateOnly(2026, 1, 4), new DateOnly(2026, 2, 1));
        var future = Add(100m, new DateOnly(2026, 5, 1));
        var revoked = Add(100m, new DateOnly(2026, 6, 1));
        revoked.Revoke(DateTime.UtcNow, "x");

        var result = await Monitor.Handle(new(2026, Day), CancellationToken.None);

        Assert.Equal([active.Id, warning.Id, exhausted.Id, expired.Id, future.Id, revoked.Id], result.Declarations.Select(d => d.Id));
        Assert.Equal(["active", "active", "exhausted", "expired", "not_yet_valid", "revoked"], result.Declarations.Select(d => d.Status));
        Assert.Equal(["ok", "warning", "critical", "critical", "ok", "critical"], result.Declarations.Select(d => d.Alert));
        Assert.Equal((80m, -28), (result.Declarations[1].UsagePercentage, result.Declarations[3].DaysToExpiry));
        Assert.Equal((600m, 180m, 420m), (result.Totals.Plafond, result.Totals.Consumed, result.Totals.Residual));
    }

    [Fact]
    public async Task Monitor_DefaultsToToday()
    {
        _ = Add(100m, new DateOnly(2026, 1, 1));

        var result = await Monitor.Handle(new(2026, null), CancellationToken.None);

        Assert.Equal((new DateOnly(2026, 4, 10), string.Empty), (result.AsOf, result.Declarations[0].ContactName));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Monitor.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public async Task Revoke_RecordsTheRevocationOnce()
    {
        var declaration = Add(100m, new DateOnly(2026, 1, 1));

        var result = await Revoke.Handle(new(declaration.Id, "withdrawn"), CancellationToken.None);
        var again = await Assert.ThrowsAsync<ConflictException>(() => Revoke.Handle(new(declaration.Id, null), CancellationToken.None));
        var unknown = await Assert.ThrowsAsync<EntityNotFoundException>(() => Revoke.Handle(new(Guid.CreateVersion7(), null), CancellationToken.None));

        Assert.Equal((declaration.Id, "2026-04-10T08:00:00+00:00", "withdrawn"), (result.Id, result.RevokedAt, result.RevocationReason));
        Assert.True(declaration.IsRevoked);
        Assert.Equal((ItalianVatRefusals.DeclarationAlreadyRevoked, ItalianVatRefusals.DeclarationNotFound), (again.Code, unknown.Code));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Revoke.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Validators_NameTheFields()
    {
        var check = new CheckItalianVatPlafondQueryValidator();

        Assert.Equal(["contact_id", "date", "amount"], check.Validate(new CheckItalianVatPlafondQuery(null, null, null, null)).Errors.Select(e => e.PropertyName));
        Assert.Equal(["amount"], check.Validate(new CheckItalianVatPlafondQuery(_contact.Id, Day, 0m, null)).Errors.Select(e => e.PropertyName));
        Assert.False(new GetItalianVatPlafondMonitorQueryValidator().Validate(new GetItalianVatPlafondMonitorQuery(null, null)).IsValid);
        Assert.False(new GetItalianVatPlafondMonitorQueryValidator().Validate(new GetItalianVatPlafondMonitorQuery(1999, null)).IsValid);
        Assert.True(new GetItalianVatPlafondMonitorQueryValidator().Validate(new GetItalianVatPlafondMonitorQuery(2100, null)).IsValid);
        Assert.False(new RevokeItalianVatDeclarationCommandValidator().Validate(new RevokeItalianVatDeclarationCommand(Guid.CreateVersion7(), new string('x', 201))).IsValid);
        Assert.True(new RevokeItalianVatDeclarationCommandValidator().Validate(new RevokeItalianVatDeclarationCommand(Guid.CreateVersion7(), null)).IsValid);
    }

    private DeclarationOfIntent Add(decimal plafond, DateOnly from, DateOnly? to = null)
    {
        var declaration = new DeclarationOfIntent(new DeclarationTerms(
            _contact.Id,
            DeclarationDirections.Received,
            "12345678901234567-000001",
            from,
            2026,
            plafond,
            from,
            to ?? new DateOnly(2026, 12, 31)));
        _declarations.Items.Add(declaration);
        return declaration;
    }
}
