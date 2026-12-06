// <copyright file="QuoteTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class QuoteTests
{
    private static readonly DateOnly Date = new(2026, 3, 1);

    [Fact]
    public void Constructor_SetsTheDefaults()
    {
        var contact = Guid.NewGuid();

        var quote = new Quote(contact, " QT-2026-0001 ", Date, " EUR ");

        Assert.Equal(contact, quote.ContactId);
        Assert.Equal("QT-2026-0001", quote.QuoteNumber);
        Assert.Equal(Date, quote.Date);
        Assert.Equal("EUR", quote.Currency);
        Assert.Equal(QuoteStatus.Draft, quote.Status);
        Assert.Equal(1, quote.RevisionNumber);
        Assert.True(quote.IsCurrentRevision);
        Assert.Null(quote.TenantId);
        Assert.Null(quote.QuoteGroupUuid);
        Assert.True(quote.IsOpen);
        Assert.False(quote.IsSigned);
        Assert.False(quote.AllowOptionalSelection);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void Constructor_BlankNumber_Throws(string number) =>
        Assert.Throws<ArgumentException>(() => new Quote(Guid.NewGuid(), number, Date, "EUR"));

    [Fact]
    public void Constructor_TooLongNumber_Throws() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Quote(Guid.NewGuid(), new string('9', 256), Date, "EUR"));

    [Theory]
    [InlineData("EU")]
    [InlineData("EURO")]
    public void Constructor_CurrencyWithoutThreeCharacters_Throws(string currency) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => new Quote(Guid.NewGuid(), "QT-1", Date, currency));

    [Fact]
    public void Constructor_BlankCurrency_Throws() =>
        Assert.Throws<ArgumentException>(() => new Quote(Guid.NewGuid(), "QT-1", Date, " "));

    [Fact]
    public void Setters_ChangeTheHeader()
    {
        var quote = SalesFixtures.Quote();
        var contact = Guid.NewGuid();

        quote.AssignTenant(Guid.Empty);
        quote.ChangeContact(contact);
        quote.ChangeDate(Date);
        quote.ChangeCurrency("CHF");
        quote.SetValidUntil(Date.AddDays(30));
        quote.SetTexts("  notes ", "  text ");
        quote.SetRevisionNotes(" why ");
        quote.SetAllowOptionalSelection(allowed: true);

        Assert.Equal(Guid.Empty, quote.TenantId);
        Assert.Equal(contact, quote.ContactId);
        Assert.Equal(Date, quote.Date);
        Assert.Equal("CHF", quote.Currency);
        Assert.Equal(Date.AddDays(30), quote.ValidUntil);
        Assert.Equal("notes", quote.Notes);
        Assert.Equal("text", quote.CustomText);
        Assert.Equal("why", quote.RevisionNotes);
        Assert.True(quote.AllowOptionalSelection);
    }

    [Fact]
    public void SetTexts_BlankValuesBecomeNullAndLongOnesAreRejected()
    {
        var quote = SalesFixtures.Quote();
        quote.SetTexts("a", "b");

        quote.SetTexts(" ", null);
        quote.SetRevisionNotes(" ");

        Assert.Null(quote.Notes);
        Assert.Null(quote.CustomText);
        Assert.Null(quote.RevisionNotes);
        Assert.Throws<ArgumentOutOfRangeException>(() => quote.SetTexts(new string('x', Quote.NotesMaxLength + 1), null));
        Assert.Throws<ArgumentOutOfRangeException>(() => quote.SetTexts(null, new string('x', Quote.CustomTextMaxLength + 1)));
        Assert.Throws<ArgumentOutOfRangeException>(() => quote.SetRevisionNotes(new string('x', Quote.NotesMaxLength + 1)));
    }

    [Fact]
    public void SetCommercialTermsAndTotals_StoreTheValues()
    {
        var quote = SalesFixtures.Quote();
        var list = Guid.NewGuid();
        var policy = Guid.NewGuid();

        quote.SetCommercialTerms(list, policy, " 30 days ", " DAP ");
        quote.SetTotals(100m, 10m, 90m, 19.8m, 109.8m);

        Assert.Equal(list, quote.PriceListId);
        Assert.Equal(policy, quote.DiscountPolicyId);
        Assert.Equal("30 days", quote.PaymentTerms);
        Assert.Equal("DAP", quote.ShippingTerms);
        Assert.Equal((100m, 10m, 90m, 19.8m, 109.8m), (quote.Subtotal, quote.DiscountAmount, quote.TotalNet, quote.TotalTax, quote.TotalGross));
    }

    [Fact]
    public void ChangeStatus_FollowsTheStateMachine()
    {
        var quote = SalesFixtures.Quote();

        quote.ChangeStatus(QuoteStatus.Draft);
        quote.ChangeStatus(QuoteStatus.Sent);
        quote.ChangeStatus(QuoteStatus.Accepted);

        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.False(quote.IsOpen);
    }

    [Fact]
    public void ChangeStatus_ForbiddenMove_ThrowsWithTheCodeAndTheStatuses()
    {
        var quote = SalesFixtures.Quote(status: QuoteStatus.Sent);

        var error = Assert.Throws<BusinessRuleViolationException>(() => quote.ChangeStatus(QuoteStatus.Draft));

        Assert.Equal(Quote.InvalidStatusTransitionCode, error.Code);
        Assert.Equal("sent", error.Parameters!["from"]);
        Assert.Equal("draft", error.Parameters["to"]);
        Assert.Equal(QuoteStatus.Sent, quote.Status);
        Assert.Throws<ArgumentNullException>(() => quote.ChangeStatus(null!));
    }

    [Fact]
    public void Sign_AcceptsTheQuoteAndRecordsTheSignature()
    {
        var quote = SalesFixtures.Quote();

        quote.Sign(" Jane ", "data", SalesFixtures.Now);

        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Equal("Jane", quote.SignedBy);
        Assert.Equal("data", quote.SignatureData);
        Assert.Equal(SalesFixtures.Now, quote.SignedAt);
        Assert.True(quote.IsSigned);
    }

    [Fact]
    public void Sign_BlankSignerOrClosedQuote_ThrowsWithoutChangingTheQuote()
    {
        var draft = SalesFixtures.Quote();
        var rejected = SalesFixtures.Quote(status: QuoteStatus.Rejected);

        Assert.Throws<ArgumentException>(() => draft.Sign(" ", "data", SalesFixtures.Now));
        Assert.Throws<BusinessRuleViolationException>(() => rejected.Sign("Jane", "data", SalesFixtures.Now));

        Assert.Equal(QuoteStatus.Draft, draft.Status);
        Assert.Null(draft.SignedAt);
        Assert.Null(rejected.SignedAt);
    }

    [Fact]
    public void MarkConvertedToOrder_LinksTheOrderAndAcceptsTheQuote()
    {
        var quote = SalesFixtures.Quote(status: QuoteStatus.Sent);
        var order = Guid.NewGuid();

        quote.MarkConvertedToOrder(order);

        Assert.Equal(order, quote.ConvertedToOrderId);
        Assert.Equal(QuoteStatus.Accepted, quote.Status);
        Assert.Throws<BusinessRuleViolationException>(() => SalesFixtures.Quote(status: QuoteStatus.Expired).MarkConvertedToOrder(order));
    }

    [Fact]
    public void Expire_MovesAnOpenQuoteAndRefusesAnAcceptedOne()
    {
        var sent = SalesFixtures.Quote(status: QuoteStatus.Sent);

        sent.Expire();

        Assert.Equal(QuoteStatus.Expired, sent.Status);
        Assert.Throws<BusinessRuleViolationException>(() => SalesFixtures.Quote(status: QuoteStatus.Accepted).Expire());
    }

    [Fact]
    public void StartGroup_UsesTheQuoteIdentifierAndKeepsAnExistingGroup()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", Date, "EUR");

        quote.StartGroup();
        var group = quote.QuoteGroupUuid;
        quote.StartGroup();

        Assert.Equal(quote.Id, group);
        Assert.Equal(group, quote.QuoteGroupUuid);
    }

    [Fact]
    public void Supersede_ClosesTheQuoteAndStartsItsGroup()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", Date, "EUR");

        quote.Supersede(SalesFixtures.Now);

        Assert.Equal(QuoteStatus.Superseded, quote.Status);
        Assert.Equal(SalesFixtures.Now, quote.SupersededAt);
        Assert.False(quote.IsCurrentRevision);
        Assert.Equal(quote.Id, quote.QuoteGroupUuid);
        Assert.Throws<BusinessRuleViolationException>(() => SalesFixtures.Quote(status: QuoteStatus.Accepted).Supersede(SalesFixtures.Now));
    }

    [Fact]
    public void CreateRevision_CopiesTheCommercialAttributesAndLinksTheQuote()
    {
        var quote = SalesFixtures.Quote(validUntil: Date.AddDays(10), contact: Guid.NewGuid());
        var list = Guid.NewGuid();
        quote.SetCommercialTerms(list, null, "30 days", "DAP");
        quote.SetTexts("notes", "text");
        quote.SetAllowOptionalSelection(allowed: true);
        quote.Supersede(SalesFixtures.Now);

        var revision = quote.CreateRevision("QT-2026-0002", Date);

        Assert.NotEqual(quote.Id, revision.Id);
        Assert.Equal("QT-2026-0002", revision.QuoteNumber);
        Assert.Equal(Date, revision.Date);
        Assert.Equal(quote.ContactId, revision.ContactId);
        Assert.Equal(quote.Currency, revision.Currency);
        Assert.Equal(2, revision.RevisionNumber);
        Assert.Equal(quote.Id, revision.RevisionOfQuoteId);
        Assert.Equal(quote.QuoteGroupUuid, revision.QuoteGroupUuid);
        Assert.Equal(QuoteStatus.Draft, revision.Status);
        Assert.True(revision.IsCurrentRevision);
        Assert.True(revision.AllowOptionalSelection);
        Assert.Equal(list, revision.PriceListId);
        Assert.Equal("30 days", revision.PaymentTerms);
        Assert.Equal("DAP", revision.ShippingTerms);
        Assert.Equal(quote.ValidUntil, revision.ValidUntil);
        Assert.Equal("notes", revision.Notes);
        Assert.Equal("text", revision.CustomText);
    }

    [Fact]
    public void CreateRevision_OfAQuoteWithoutGroup_UsesItsIdentifierAsGroup()
    {
        var quote = new Quote(Guid.NewGuid(), "QT-1", Date, "EUR");

        var revision = quote.CreateRevision("QT-2", Date);

        Assert.Equal(quote.Id, revision.QuoteGroupUuid);
    }
}
