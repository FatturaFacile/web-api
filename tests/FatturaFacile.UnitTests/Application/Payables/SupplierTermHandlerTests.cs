// <copyright file="SupplierTermHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payables;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Payables;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Payables;

public sealed class SupplierTermHandlerTests : IDisposable
{
    private readonly PayablesHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Create_WithAPercentageAndDays_SavesTheAgreement()
    {
        var supplier = _harness.AddSupplier("Acme");

        var term = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2m, days: 10, netDays: 30, reference: "C-1", from: "2026-01-01", to: "2026-12-31", notes: "Framework")));

        Assert.Equal((supplier.Id, "2.00", 10, 30, "C-1", true, "Framework"), (term.SupplierId, term.SkontoPercentage, term.SkontoDays, term.NetDays, term.Reference, term.IsActive, term.Notes));
        Assert.Equal((new DateOnly(2026, 1, 1), new DateOnly(2026, 12, 31), null), (term.ValidFrom, term.ValidTo, term.Clause));
        var stored = Assert.Single(_harness.Repository<PayableSupplierTerm>().Items);
        Assert.Equal((term.Id, _harness.Tenant.Id), (stored.Id, stored.TenantId));
    }

    [Fact]
    public async Task Create_FromAClause_ReadsTheTerms()
    {
        var supplier = _harness.AddSupplier("Acme");

        var term = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, clause: "30 gg data fattura, 2% skonto entro 10 gg")));

        Assert.Equal(("2.00", 10, 30, "30 gg data fattura, 2% skonto entro 10 gg"), (term.SkontoPercentage, term.SkontoDays, term.NetDays, term.Clause));
    }

    [Fact]
    public async Task Create_LetsThePercentageAndTheDaysWinOverTheClause()
    {
        var supplier = _harness.AddSupplier("Acme");

        var term = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, clause: "2% entro 10 gg", percentage: 3m, days: 20, netDays: 60)));
        var unreadable = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, clause: "pay when you can", percentage: 1m, days: 5)));

        Assert.Equal(("3.00", 20, 60), (term.SkontoPercentage, term.SkontoDays, term.NetDays));
        Assert.Equal(("1.00", 5, "pay when you can"), (unreadable.SkontoPercentage, unreadable.SkontoDays, unreadable.Clause));
    }

    [Fact]
    public async Task Create_TruncatesThePercentageToTwoDecimals()
    {
        var supplier = _harness.AddSupplier("Acme");

        var term = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2.999m, days: 10)));

        Assert.Equal("2.99", term.SkontoPercentage);
    }

    [Fact]
    public async Task Create_RefusesAClauseWithoutADiscountAndUnusableTerms()
    {
        var supplier = _harness.AddSupplier("Acme");

        var unreadable = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, clause: "net 30"))));
        var tiny = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 0.004m, days: 10))));
        var big = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 100.5m, days: 10))));
        var noDays = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2m))));
        var nothing = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id))));

        Assert.Equal(PayableErrors.ClauseNotUnderstood, unreadable.Code);
        Assert.All(new[] { tiny, big, noDays, nothing }, failure => Assert.Equal(PayableErrors.SkontoTermsInvalid, failure.Code));
        Assert.Empty(_harness.Repository<PayableSupplierTerm>().Items);
    }

    [Fact]
    public async Task Update_ChangesOnlyTheFieldsThatWereSent()
    {
        var supplier = _harness.AddSupplier("Acme");
        var created = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2m, days: 10, netDays: 30, reference: "C-1", notes: "Old")));

        var notes = await _harness.Send(new UpdateSupplierTermCommand(created.Id, new SupplierTermInput { Notes = new Optional<string?>("New") }));
        var cleared = await _harness.Send(new UpdateSupplierTermCommand(created.Id, new SupplierTermInput { Reference = new Optional<string?>(value: null), IsActive = new Optional<bool?>(value: false) }));
        var percentage = await _harness.Send(new UpdateSupplierTermCommand(created.Id, new SupplierTermInput { SkontoPercentage = new Optional<decimal?>(3m), ValidFrom = new Optional<string?>("2026-02-01"), ValidTo = new Optional<string?>("2026-03-01") }));

        Assert.Equal(("2.00", 10, 30, "C-1", "New", true), (notes.SkontoPercentage, notes.SkontoDays, notes.NetDays, notes.Reference, notes.Notes, notes.IsActive));
        Assert.Equal((null, false, "New"), (cleared.Reference, cleared.IsActive, cleared.Notes));
        Assert.Equal(("3.00", 10, new DateOnly(2026, 2, 1), new DateOnly(2026, 3, 1)), (percentage.SkontoPercentage, percentage.SkontoDays, percentage.ValidFrom, percentage.ValidTo));
        Assert.False(percentage.IsActive);
    }

    [Fact]
    public async Task Update_FromANewClause_ReplacesTheDiscount()
    {
        var supplier = _harness.AddSupplier("Acme");
        var created = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2m, days: 10, netDays: 30)));

        var changed = await _harness.Send(new UpdateSupplierTermCommand(created.Id, new SupplierTermInput { Clause = new Optional<string?>("5% entro 8 gg") }));

        Assert.Equal(("5.00", 8, "5% entro 8 gg", 30), (changed.SkontoPercentage, changed.SkontoDays, changed.Clause, changed.NetDays));
    }

    [Fact]
    public async Task Update_OfAnUnknownAgreement_FailsWith404()
    {
        var failure = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new UpdateSupplierTermCommand(Guid.NewGuid(), new SupplierTermInput())));

        Assert.Equal(PayableErrors.SupplierTermNotFound, failure.Code);
    }

    [Fact]
    public async Task Delete_RemovesTheAgreementOrFailsWith404()
    {
        var supplier = _harness.AddSupplier("Acme");
        var created = await _harness.Send(new CreateSupplierTermCommand(Input(supplier.Id, percentage: 2m, days: 10)));

        var deleted = await _harness.Send(new DeleteSupplierTermCommand(created.Id));
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => _harness.Send(new DeleteSupplierTermCommand(created.Id)));

        Assert.True(deleted);
        Assert.Equal(PayableErrors.SupplierTermNotFound, missing.Code);
        Assert.Empty(_harness.Repository<PayableSupplierTerm>().Items);
    }

    [Fact]
    public async Task List_ReturnsTheAgreementsBySupplierAndRecency()
    {
        var acme = _harness.AddSupplier("Acme");
        var other = _harness.AddSupplier("Other");
        var older = await _harness.Send(new CreateSupplierTermCommand(Input(acme.Id, percentage: 1m, days: 5, from: "2026-01-01")));
        var newer = await _harness.Send(new CreateSupplierTermCommand(Input(acme.Id, percentage: 2m, days: 10, from: "2026-06-01")));
        _ = await _harness.Send(new CreateSupplierTermCommand(Input(other.Id, percentage: 3m, days: 15)));

        var all = await _harness.Send(new ListSupplierTermsQuery(null));
        var blank = await _harness.Send(new ListSupplierTermsQuery("  "));
        var ofAcme = await _harness.Send(new ListSupplierTermsQuery(acme.Id.ToString("D")));
        var garbage = await _harness.Send(new ListSupplierTermsQuery("not-a-uuid"));

        Assert.Equal(3, all.Count);
        Assert.Equal(3, blank.Count);
        Assert.Equal([newer.Id, older.Id], ofAcme.Select(t => t.Id));
        Assert.Empty(garbage);
    }

    [Fact]
    public async Task Parse_ReadsAClauseWithoutSavingAnything()
    {
        var terms = await _harness.Send(new ParseSupplierTermClauseQuery { Clause = new Optional<string?>("2% Skonto innerhalb 10 Tagen, netto 30 Tage") });
        var shortTerms = await _harness.Send(new ParseSupplierTermClauseQuery { Clause = new Optional<string?>("2/10 net 30") });
        var unreadable = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new ParseSupplierTermClauseQuery { Clause = new Optional<string?>("pay soon") }));
        var none = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => _harness.Send(new ParseSupplierTermClauseQuery()));

        Assert.Equal(("2.00", 10, 30), (terms.SkontoPercentage, terms.SkontoDays, terms.NetDays));
        Assert.Equal(("2.00", 10, 30), (shortTerms.SkontoPercentage, shortTerms.SkontoDays, shortTerms.NetDays));
        Assert.Equal(PayableErrors.ClauseNotUnderstood, unreadable.Code);
        Assert.Equal(PayableErrors.ClauseNotUnderstood, none.Code);
        Assert.Empty(_harness.Repository<PayableSupplierTerm>().Items);
    }

    [Fact]
    public void Handlers_RejectANullRequest()
    {
        Rejects(() => _harness.Service<CreateSupplierTermCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<UpdateSupplierTermCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<DeleteSupplierTermCommandHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<ListSupplierTermsQueryHandler>().Handle(null!, CancellationToken.None));
        Rejects(() => new ParseSupplierTermClauseQueryHandler().Handle(null!, CancellationToken.None));
        Rejects(() => _harness.Service<SupplierTermWriter>().CreateAsync(null!, CancellationToken.None));
        Rejects(() => _harness.Service<SupplierTermWriter>().UpdateAsync(Guid.NewGuid(), null!, CancellationToken.None));
        Assert.Throws<ArgumentNullException>(() => SupplierTermPresenter.Map(null!));
    }

    private static void Rejects<T>(Func<Task<T>> call)
    {
        void Invoke() => _ = call();
        Assert.Throws<ArgumentNullException>(Invoke);
    }

    [System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A test builder that mirrors the fields of the request.")]
    private static SupplierTermInput Input(
        Guid supplier,
        string? clause = null,
        decimal? percentage = null,
        int? days = null,
        int? netDays = null,
        string? reference = null,
        string? from = null,
        string? to = null,
        string? notes = null) => new()
        {
            SupplierId = new Optional<Guid?>(supplier),
            Clause = new Optional<string?>(clause),
            SkontoPercentage = new Optional<decimal?>(percentage),
            SkontoDays = new Optional<int?>(days),
            NetDays = new Optional<int?>(netDays),
            Reference = new Optional<string?>(reference),
            ValidFrom = new Optional<string?>(from),
            ValidTo = new Optional<string?>(to),
            Notes = new Optional<string?>(notes),
        };
}
