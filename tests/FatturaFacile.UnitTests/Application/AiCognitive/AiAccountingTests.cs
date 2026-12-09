// <copyright file="AiAccountingTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.AiCognitive.Accounting;
using FatturaFacile.Application.AiCognitive.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Banking;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AiCognitive;

public sealed class AiAccountingTests
{
    private const string FullAnswer = /*lang=json,strict*/ "{\"account_code\":\"6500\",\"vat_code\":\"MWST81\",\"cost_center_code\":\"CC1\",\"field_confidences\":{\"account\":0.95,\"vat\":0.9,\"cost_center\":0.8},\"overall_confidence\":0.92,\"reasoning\":\"Office supplies\"}";

    private static readonly CodingRequest Request = new("Papeterie Muller office paper", 120m, "Papeterie Muller", "bank_transaction", "tx-1");

    [Fact]
    public async Task Coding_ProposesTheCodesOfTheCompanyWithTheLowestConfidence()
    {
        var h = Seeded();
        h.Base.Gateway.Answer = FullAnswer;

        var suggestion = await h.Coding.SuggestAsync(h.Base.UserId, Request, default);

        Assert.Equal(SuggestionKinds.AccountingCoding, suggestion.Kind);
        Assert.Equal(0.8m, suggestion.Confidence);
        var payload = JsonElement.Parse(suggestion.ProposedPayloadJson);
        Assert.Equal("6500", payload.GetProperty("account_code").GetString());
        Assert.Equal("MWST81", payload.GetProperty("vat_code").GetString());
        Assert.Equal(8.1m, payload.GetProperty("vat_rate").GetDecimal());
        Assert.Equal(h.CostCenters.Items[0].Id.ToString("D"), payload.GetProperty("cost_center_id").GetString());
        Assert.Equal("Office supplies", suggestion.Reasoning);
        Assert.Equal(120m, suggestion.Amount);
        var request = Assert.Single(h.Base.Gateway.Requests);
        Assert.Equal(AiTaskTypes.AccountingCoding, request.TaskType);
        Assert.Contains("6500 Office supplies", request.Prompt, StringComparison.Ordinal);
        Assert.Contains("MWST81 8.1", request.Prompt, StringComparison.Ordinal);
        Assert.Contains("statutory rates: 8.1, 3.8, 2.6, 0.0", request.Prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coding_ReturnsTheOpenSuggestionWhenTheSourceWasAlreadyAnalysed()
    {
        var h = Seeded();
        h.Base.Gateway.Answer = FullAnswer;

        var first = await h.Coding.SuggestAsync(h.Base.UserId, Request, default);
        var second = await h.Coding.SuggestAsync(h.Base.UserId, Request, default);

        Assert.Same(first, second);
        Assert.Single(h.Base.Suggestions.Items);
    }

    [Fact]
    public async Task Coding_TreatsACodeOutsideTheListsAsNoAnswer()
    {
        var h = Seeded();
        h.Base.Gateway.Answer = /*lang=json,strict*/ "{\"account_code\":\"9999\",\"vat_code\":\"MWST81\",\"cost_center_code\":\"NOPE\",\"overall_confidence\":0.9}";

        var suggestion = await h.Coding.SuggestAsync(null, Request, default);

        var payload = JsonElement.Parse(suggestion.ProposedPayloadJson);
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("account_code").ValueKind);
        Assert.Equal(JsonValueKind.Null, payload.GetProperty("cost_center_id").ValueKind);
        var confidences = JsonElement.Parse(suggestion.FieldConfidencesJson!);
        Assert.Equal(0m, confidences.GetProperty("account").GetDecimal());
        Assert.Equal(0.9m, confidences.GetProperty("vat").GetDecimal());
        Assert.False(confidences.TryGetProperty("cost_center", out _));
        Assert.Equal(0m, suggestion.Confidence);
    }

    [Fact]
    public async Task Coding_WithoutCostCentersOrAmountOrCounterpartyStillWorks()
    {
        var h = Seeded();
        h.Base.Gateway.Answer = /*lang=json,strict*/ "{\"account_code\":\"6500\",\"vat_code\":\"MWST81\",\"overall_confidence\":0.9}";

        var suggestion = await h.Coding.SuggestAsync(null, new CodingRequest("A plain description", Amount: null, Counterparty: null, "document", SourceReference: null), default);

        Assert.Equal(0.9m, suggestion.Confidence);
        Assert.Null(suggestion.Amount);
        Assert.Contains("amount: unknown", h.Base.Gateway.Requests.Single().Prompt, StringComparison.Ordinal);
        Assert.Contains("Counterparty: unknown", h.Base.Gateway.Requests.Single().Prompt, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coding_UsesTheCountryOfTheCompanyAndTheSwissDefault()
    {
        var italian = new AiCopilotHarness("it");
        _ = italian.AddAccount("6500", "Office supplies");
        _ = italian.AddVatCode("IVA22", 22m, "IT");
        italian.Base.Gateway.Answer = /*lang=json,strict*/ "{\"account_code\":\"6500\",\"vat_code\":\"IVA22\",\"overall_confidence\":0.9}";
        var unknown = new AiCopilotHarness();
        unknown.Tenants.Items.Clear();
        _ = unknown.AddAccount("6500", "Office supplies");
        _ = unknown.AddVatCode("MWST81", 8.1m);
        unknown.Base.Gateway.Answer = /*lang=json,strict*/ "{\"account_code\":\"6500\",\"vat_code\":\"MWST81\",\"overall_confidence\":0.9}";

        var it = await italian.Coding.SuggestAsync(null, Request, default);
        var ch = await unknown.Coding.SuggestAsync(null, Request, default);

        Assert.Contains("IVA22", it.ProposedPayloadJson, StringComparison.Ordinal);
        Assert.Contains("statutory rates: 22.0, 10.0", italian.Base.Gateway.Requests.Single().Prompt, StringComparison.Ordinal);
        Assert.Contains("MWST81", ch.ProposedPayloadJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Coding_RefusesEmptyListsAndUnreadableAnswers()
    {
        var empty = new AiCopilotHarness();
        var h = Seeded();
        h.Base.Gateway.Answer = "this is not json";

        var lists = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => empty.Coding.SuggestAsync(null, Request, default));
        var unreadable = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => h.Coding.SuggestAsync(null, Request, default));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => h.Coding.SuggestAsync(null, null!, default));

        Assert.Equal(AiCognitiveErrors.CodingListsEmpty, lists.Code);
        Assert.Equal(AiCognitiveErrors.UnreadableCoding, unreadable.Code);
        Assert.Empty(empty.Base.Gateway.Requests);
    }

    [Fact]
    public async Task Catalogue_OffersOnlyActiveExpenseAccountsOfTheCountry()
    {
        var h = new AiCopilotHarness();
        _ = h.AddAccount("6500", "Office supplies");
        _ = h.AddAccount("3000", "Sales", LedgerAccountTypes.Revenue);
        _ = h.AddVatCode("MWST81", 8.1m);
        _ = h.AddVatCode("IVA22", 22m, "IT");
        _ = h.AddCostCenter("CC1", "Sales");

        var (accounts, codes, centers) = await h.Catalogue.LoadAsync("CH", default);

        Assert.Equal("6500", Assert.Single(accounts).AccountCode);
        Assert.Equal("MWST81", Assert.Single(codes).Code);
        Assert.Single(centers);
    }

    [Fact]
    public async Task CodingHandler_MapsTheSuggestionAndTheValidatorChecksTheRules()
    {
        var h = Seeded();
        h.Base.Gateway.Answer = FullAnswer;
        var handler = new SuggestCodingCommandHandler(h.Coding, h.Base.User.Object, TestMapper.Create());
        var command = new SuggestCodingCommand
        {
            Description = new Optional<string?>("Papeterie Muller office paper"),
            Amount = new Optional<decimal?>(120m),
            Counterparty = new Optional<string?>("Papeterie Muller"),
            SourceType = new Optional<string?>("expense_receipt"),
            SourceReference = new Optional<string?>("r-1"),
        };

        var dto = await handler.Handle(command, default);

        Assert.Equal(SuggestionKinds.AccountingCoding, dto.Kind);
        Assert.Equal("expense_receipt", dto.SourceType);
        Assert.Equal("accounting_coding", dto.Workflow);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
        Assert.True((await new SuggestCodingCommandValidator().ValidateAsync(command)).IsValid);
    }

    [Fact]
    public void CodingValidator_RefusesMissingShortLongAndUnknownValues()
    {
        var validator = new SuggestCodingCommandValidator();

        var missing = validator.Validate(new SuggestCodingCommand());
        var shortText = validator.Validate(new SuggestCodingCommand { Description = new Optional<string?>("ab"), SourceType = new Optional<string?>("document") });
        var invalid = validator.Validate(new SuggestCodingCommand
        {
            Description = new Optional<string?>(new string('x', 2001)),
            Counterparty = new Optional<string?>(new string('c', 256)),
            SourceType = new Optional<string?>("other"),
            SourceReference = new Optional<string?>(new string('r', 200)),
        });

        Assert.Contains(missing.Errors, e => string.Equals(e.PropertyName, "description", StringComparison.Ordinal));
        Assert.Contains(missing.Errors, e => string.Equals(e.PropertyName, "source_type", StringComparison.Ordinal));
        Assert.Contains(shortText.Errors, e => string.Equals(e.PropertyName, "description", StringComparison.Ordinal) && e.ErrorMessage.Contains("at least 3", StringComparison.Ordinal));
        Assert.Equal(new[] { "counterparty", "description", "source_reference", "source_type" }, invalid.Errors.Select(e => e.PropertyName).Distinct().Order(StringComparer.Ordinal));
    }

    [Fact]
    public async Task Reconciliation_ProposesAnExactMatchAndIgnoresTheOtherMovements()
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Rossi SA");
        var invoice = h.AddInvoice(contact, "INV-2026-001", 100m);
        _ = h.AddLine(100m, "Payment INV-2026-001 Rossi SA");
        _ = h.AddLine(999m, "Unrelated transfer");
        _ = h.AddLine(50m, "Debit", direction: BankingVocabulary.Debit);
        h.AddLine(70m, "Already matched").MatchDocument("invoice", invoice.Id, 70m, notes: null);

        var found = await h.Reconciliation.SuggestAsync(h.Base.UserId, 200, default);

        var suggestion = Assert.Single(found);
        Assert.Equal(SuggestionKinds.ReconciliationMatch, suggestion.Kind);
        Assert.True(suggestion.Confidence >= ReconciliationMatcher.AutoThreshold);
        Assert.Equal(SuggestionPriorities.Normal, suggestion.Priority);
        var payload = JsonElement.Parse(suggestion.ProposedPayloadJson);
        Assert.Equal(invoice.Id.ToString("D"), payload.GetProperty("invoice_id").GetString());
        Assert.Equal("exact", payload.GetProperty("match_type").GetString());
        Assert.Contains("names the invoice number", suggestion.Reasoning, StringComparison.Ordinal);
        Assert.Contains(invoice.Id.ToString("D"), suggestion.CitationsJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Reconciliation_WithNothingToMatchReturnsNothing()
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Rossi SA");
        _ = h.AddInvoice(contact, "INV-1", 100m);

        var none = await h.Reconciliation.SuggestAsync(null, 10, default);
        _ = h.AddLine(5000m, "Nothing like it");
        var noMatch = await h.Reconciliation.SuggestAsync(null, 10, default);

        Assert.Empty(none);
        Assert.Empty(noMatch);
        Assert.Empty(h.Base.Suggestions.Items);
    }

    [Fact]
    public async Task Reconciliation_ProposesAGroupedAndAPartialMatchWithLowPriority()
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Bianchi AG");
        var first = h.AddInvoice(contact, "INV-A", 100m);
        var second = h.AddInvoice(contact, "INV-B", 200m);
        _ = h.AddLine(300m, "Lump sum without reference", booked: ReferenceDay(-1));
        var partial = h.AddInvoice(h.Base.AddContact(company: "Verdi SA"), "INV-C", 1000m);
        _ = h.AddLine(400m, "Part payment INV-C", booked: ReferenceDay(-2));

        var found = await h.Reconciliation.SuggestAsync(null, 10, default);

        Assert.Equal(2, found.Count);
        var grouped = found.Single(s => s.ProposedPayloadJson.Contains("\"grouped\"", StringComparison.Ordinal));
        Assert.Equal(0.7m, grouped.Confidence);
        Assert.Equal(SuggestionPriorities.Low, grouped.Priority);
        Assert.Contains(first.Id.ToString("D"), grouped.ProposedPayloadJson, StringComparison.Ordinal);
        Assert.Contains(second.Id.ToString("D"), grouped.ProposedPayloadJson, StringComparison.Ordinal);
        var part = found.Single(s => s.ProposedPayloadJson.Contains("\"partial\"", StringComparison.Ordinal));
        Assert.Contains(partial.Id.ToString("D"), part.ProposedPayloadJson, StringComparison.Ordinal);
    }

    [Fact]
    public async Task ReconciliationHandler_UsesTheLimitAndTheDefault()
    {
        var h = new AiCopilotHarness();
        var contact = h.Base.AddContact(company: "Rossi SA");
        _ = h.AddInvoice(contact, "INV-1", 100m);
        _ = h.AddInvoice(contact, "INV-2", 50m);
        _ = h.AddLine(100m, "INV-1 Rossi SA", booked: ReferenceDay(0));
        _ = h.AddLine(50m, "INV-2 Rossi SA", booked: ReferenceDay(-3));
        var handler = new SuggestReconciliationCommandHandler(h.Reconciliation, h.Base.User.Object, TestMapper.Create());

        var one = await handler.Handle(new SuggestReconciliationCommand { Limit = new Optional<int?>(1) }, default);
        var all = await handler.Handle(new SuggestReconciliationCommand(), default);

        Assert.Single(one);
        Assert.Equal(2, all.Count);
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public void Matcher_ReturnsNothingForADifferentCurrencyOrAClosedInvoice()
    {
        var payment = new IncomingPayment(Guid.NewGuid(), 100m, "CHF", new DateOnly(2026, 6, 1), "INV-1", null);

        var euro = ReconciliationMatcher.Best(payment, [Open("INV-1", 100m, "EUR")]);
        var closed = ReconciliationMatcher.Best(payment, [Open("INV-1", 0m, "CHF")]);

        Assert.Null(euro);
        Assert.Null(closed);
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationMatcher.Best(null!, []));
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationMatcher.Best(payment, null!));
    }

    [Fact]
    public void Matcher_DescribesAnExactMatchWithoutAReference()
    {
        var payment = new IncomingPayment(Guid.NewGuid(), 100m, "CHF", new DateOnly(2026, 6, 1), "transfer", "ref-9");

        var match = ReconciliationMatcher.Best(payment, [Open("INV-1", 100.02m, "CHF")]);

        Assert.NotNull(match);
        Assert.Equal(ReconciliationMatch.Exact, match.Type);
        Assert.Equal("The amount equals the open amount of the invoice.", match.Reasoning);
        Assert.Equal(1m, match.Signals["amount"]);
        Assert.Equal(0m, match.Signals["reference"]);
    }

    [Fact]
    public void Matcher_PrefersTheGroupWhenTheTextNamesAnInvoice()
    {
        var customer = Guid.NewGuid();
        var payment = new IncomingPayment(Guid.NewGuid(), 300m, "CHF", new DateOnly(2026, 6, 1), "settles inv-b", null);
        var invoices = new[] { Open("INV-A", 100m, "CHF", customer), Open("INV-B", 200m, "CHF", customer) };

        var match = ReconciliationMatcher.Best(payment, invoices);

        Assert.NotNull(match);
        Assert.Equal(ReconciliationMatch.Grouped, match.Type);
        Assert.Equal(0.93m, match.Score);
        Assert.Equal(2, match.InvoiceIds.Count);
        Assert.Equal(match.InvoiceIds[0], match.InvoiceId);
        Assert.Contains("sum of 2 open invoices", match.Reasoning, StringComparison.Ordinal);
    }

    [Fact]
    public void Matcher_FindsPairsAndTriplesWithinTheTolerance()
    {
        Assert.Equal(new[] { 0, 1 }, ReconciliationMatcher.SubsetSum([10m, 20m], 30.04m, 0.05m));
        Assert.Equal(new[] { 0, 1, 2 }, ReconciliationMatcher.SubsetSum([10m, 20m, 30m, 5m], 60m, 0.05m));
        Assert.Null(ReconciliationMatcher.SubsetSum([10m, 20m], 99m, 0.05m));
        Assert.Null(ReconciliationMatcher.SubsetSum([], 10m, 0.05m));
        var thirteen = Enumerable.Repeat(1m, 12).Append(40m).ToArray();
        Assert.Null(ReconciliationMatcher.SubsetSum(thirteen, 41m, 0.05m));
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationMatcher.SubsetSum(null!, 1m, 0m));
    }

    [Fact]
    public void Matcher_ScoresTheSimilarityOfNames()
    {
        Assert.Equal(1m, ReconciliationMatcher.NameSimilarity("payment from rossi sa", "rossi sa"));
        Assert.Equal(0m, ReconciliationMatcher.NameSimilarity("anything", "a b"));
        var fuzzy = ReconciliationMatcher.NameSimilarity("rosi", "rossi");
        Assert.InRange(fuzzy, 0.1m, 0.6m);
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationMatcher.NameSimilarity(null!, "x"));
        _ = Assert.Throws<ArgumentNullException>(() => ReconciliationMatcher.NameSimilarity("x", null!));
    }

    private static DateOnly ReferenceDay(int offset) => AiCopilotHarness.Today.AddDays(offset);

    private static OpenInvoice Open(string number, decimal remaining, string currency, Guid? customer = null) =>
        new(Guid.NewGuid(), number, customer ?? Guid.NewGuid(), new DateOnly(2026, 6, 1), currency, remaining, "Rossi SA");

    private static AiCopilotHarness Seeded()
    {
        var h = new AiCopilotHarness();
        _ = h.AddAccount("6500", "Office supplies");
        _ = h.AddVatCode("MWST81", 8.1m);
        _ = h.AddCostCenter("CC1", "Sales");
        return h;
    }
}
