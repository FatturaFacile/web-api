// <copyright file="QuotingSupportTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Conversion;
using FatturaFacile.Application.Quoting.Issuing;
using FatturaFacile.Application.Quoting.Quotes;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Quoting;

public sealed class QuotingSupportTests
{
    private readonly QuotingHarness _harness = new();

    [Fact]
    public void QuoteNumber_IsPaddedAndRevisioned()
    {
        Assert.Equal("OFF-2026-00007.01", CpqQuoteNumber.Format("OFF", 2026, 7));
        Assert.Equal("QT-2027-12345.12", CpqQuoteNumber.Format("QT", 2027, 12345, 12));
        Assert.Throws<ArgumentException>(() => CpqQuoteNumber.Format(" ", 2026, 1));
    }

    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal(QuotingErrors.QuoteNotFound, QuotingErrors.Quote().Code);
        Assert.Equal(QuotingErrors.DocumentNotFound, QuotingErrors.Document().Code);
        Assert.Equal(QuotingErrors.NoLines, QuotingErrors.WithoutLines().Code);
        Assert.Equal(QuotingErrors.DifferentQuotes, QuotingErrors.DifferentChains().Code);
        Assert.Equal(QuotingErrors.AlreadyConvertedToOrder, QuotingErrors.ConvertedToOrder("Q-1").Code);
        Assert.Equal(QuotingErrors.AlreadyConvertedToInvoice, QuotingErrors.ConvertedToInvoice("Q-1").Code);
        Assert.Equal(QuotingErrors.NotAccepted, QuotingErrors.NotAcceptedYet("Q-1", "draft").Code);
        Assert.Equal(QuotingErrors.NoCustomer, QuotingErrors.WithoutCustomer().Code);
        Assert.Equal(QuotingErrors.NothingBillable, QuotingErrors.NoBillableLine().Code);
        Assert.Contains("Q-1", QuotingErrors.NotAcceptedYet("Q-1", "draft").Message, StringComparison.Ordinal);
    }

    [Fact]
    public async Task AuditTrail_ChainsTheEvents_AndVerifiesThem()
    {
        var quote = _harness.AddQuote();

        var first = await _harness.Audit.RecordAsync(quote, "created", "user", "10.0.0.1", payload: null, CancellationToken.None);
        var second = await _harness.Audit.RecordAsync(quote, "sent", "user", ipAddress: null, new Dictionary<string, object?> { ["hash"] = "abc" }, CancellationToken.None);

        Assert.Equal((1, 2), (first.Sequence, second.Sequence));
        Assert.Null(first.PreviousHash);
        Assert.Equal(first.EventHash, second.PreviousHash);
        Assert.True(await _harness.Audit.VerifyAsync(quote, CancellationToken.None));
        Assert.True(await new QuoteAuditTrail(_harness.Events, _harness.Clock.Object).VerifyAsync(quote, CancellationToken.None));
    }

    [Fact]
    public async Task AuditTrail_ContinuesAChainWrittenByAnotherInstance()
    {
        var quote = _harness.AddQuote();
        _ = await _harness.Audit.RecordAsync(quote, "created", null, null, null, CancellationToken.None);
        var other = new QuoteAuditTrail(_harness.Events, _harness.Clock.Object);

        var next = await other.RecordAsync(quote, "viewed", "customer", null, null, CancellationToken.None);

        Assert.Equal(2, next.Sequence);
        Assert.True(await other.VerifyAsync(quote, CancellationToken.None));
    }

    [Fact]
    public async Task AuditTrail_DetectsATamperedChain()
    {
        var quote = _harness.AddQuote();
        var first = await _harness.Audit.RecordAsync(quote, "created", "user", null, null, CancellationToken.None);
        _ = await _harness.Audit.RecordAsync(quote, "sent", "user", null, null, CancellationToken.None);
        var forged = new CpqAuditEvent(quote.Id, first.Sequence, "forged", first.Actor, first.IpAddress, first.Payload, first.PreviousHash, first.EventHash, first.OccurredAt);
        _ = _harness.Events.Items.Remove(first);
        _harness.Events.Items.Add(forged);

        Assert.False(await new QuoteAuditTrail(_harness.Events, _harness.Clock.Object).VerifyAsync(quote, CancellationToken.None));
        Assert.True(await new QuoteAuditTrail(_harness.Events, _harness.Clock.Object).VerifyAsync(_harness.AddQuote(sequence: 9), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentException>(() => _harness.Audit.RecordAsync(quote, " ", null, null, null, CancellationToken.None));
    }

    [Fact]
    public async Task SaveValidator_AcceptsAMinimalDraft_AndReportsEveryBadField()
    {
        var validator = new SaveCpqQuoteCommandValidator(_harness.Clock.Object);

        var valid = await validator.ValidateAsync(new SaveCpqQuoteCommand { CustomerName = new Optional<string?>("Acme") });
        var invalid = await validator.ValidateAsync(new SaveCpqQuoteCommand
        {
            CustomerEmail = new Optional<string?>("bad"),
            Jurisdiction = new Optional<string?>("XX"),
            Currency = new Optional<string?>("USD"),
            ValidUntil = new Optional<DateOnly?>(new DateOnly(2020, 1, 1)),
            HeaderDiscountPercent = new Optional<decimal?>(101m),
            SignatureLevel = new Optional<string?>("nope"),
            AutoConvertTarget = new Optional<string?>("nope"),
            Lines = new Optional<IReadOnlyList<CpqLineInput>?>([new CpqLineInput { LineType = new Optional<string?>("bogus") }]),
            Sections = new Optional<IReadOnlyList<CpqSectionInput>?>([new CpqSectionInput()]),
        });

        Assert.True(valid.IsValid);
        var fields = invalid.Errors.Select(e => e.PropertyName).ToHashSet(StringComparer.Ordinal);
        foreach (var field in new[] { "customer_name", "customer_email", "jurisdiction", "currency", "valid_until", "header_discount_percent", "signature_level", "auto_convert_target", "lines.0.line_type", "lines.0.description", "sections.0.key", "sections.0.title" })
        {
            Assert.Contains(field, fields);
        }
    }

    [Fact]
    public async Task SaveValidator_RequiresTheGroupOfAnAlternativeLine_AndLimitsTheCounts()
    {
        var validator = new SaveCpqQuoteCommandValidator(_harness.Clock.Object);
        var alternative = new CpqLineInput
        {
            LineType = new Optional<string?>(CpqLineTypes.Product),
            Description = new Optional<string?>("Option"),
            SelectionMode = new Optional<string?>(CpqSelectionModes.AlternativeGroup),
        };

        var missingGroup = await validator.ValidateAsync(new SaveCpqQuoteCommand { CustomerName = new Optional<string?>("A"), Lines = new Optional<IReadOnlyList<CpqLineInput>?>([alternative]) });
        var tooMany = await validator.ValidateAsync(new SaveCpqQuoteCommand { CustomerName = new Optional<string?>("A"), Lines = new Optional<IReadOnlyList<CpqLineInput>?>([.. Enumerable.Repeat(alternative, 1001)]) });
        var notArray = await validator.ValidateAsync(new SaveCpqQuoteCommand { CustomerName = new Optional<string?>("A"), Lines = new Optional<IReadOnlyList<CpqLineInput>?>(null), Sections = new Optional<IReadOnlyList<CpqSectionInput>?>(null) });

        Assert.Contains(missingGroup.Errors, e => string.Equals(e.PropertyName, "lines.0.alternative_group", StringComparison.Ordinal));
        Assert.Contains(tooMany.Errors, e => string.Equals(e.PropertyName, "lines", StringComparison.Ordinal));
        Assert.Contains(notArray.Errors, e => string.Equals(e.PropertyName, "lines", StringComparison.Ordinal));
        Assert.Contains(notArray.Errors, e => string.Equals(e.PropertyName, "sections", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ReorderValidator_RequiresBothOrders_AndEveryIdentifier()
    {
        var validator = new ReorderCpqQuoteCommandValidator();

        var missing = await validator.ValidateAsync(new ReorderCpqQuoteCommand(Guid.NewGuid()));
        var invalid = await validator.ValidateAsync(new ReorderCpqQuoteCommand(Guid.NewGuid())
        {
            SectionOrder = new Optional<IReadOnlyList<string>?>(["not-a-guid"]),
            LineOrder = new Optional<IReadOnlyList<CpqLineOrderInput>?>([new CpqLineOrderInput()]),
        });
        var valid = await validator.ValidateAsync(new ReorderCpqQuoteCommand(Guid.NewGuid())
        {
            SectionOrder = new Optional<IReadOnlyList<string>?>([Guid.NewGuid().ToString()]),
            LineOrder = new Optional<IReadOnlyList<CpqLineOrderInput>?>([new CpqLineOrderInput { Id = new Optional<Guid?>(Guid.NewGuid()) }]),
        });

        Assert.Equal(["line_order", "section_order"], missing.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Contains(invalid.Errors, e => string.Equals(e.PropertyName, "section_order.0", StringComparison.Ordinal));
        Assert.Contains(invalid.Errors, e => string.Equals(e.PropertyName, "line_order.0.id", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    [Fact]
    public async Task IssueValidator_BoundsTheValidity_AndTheFlag()
    {
        var validator = new IssueCpqQuoteCommandValidator();

        var valid = await validator.ValidateAsync(new IssueCpqQuoteCommand(Guid.NewGuid()) { ValidityDays = new Optional<int?>(30), UsePin = new Optional<bool?>(true) });
        var untouched = await validator.ValidateAsync(new IssueCpqQuoteCommand(Guid.NewGuid()));
        var tooLong = await validator.ValidateAsync(new IssueCpqQuoteCommand(Guid.NewGuid()) { ValidityDays = new Optional<int?>(366) });
        var badFlag = await validator.ValidateAsync(new IssueCpqQuoteCommand(Guid.NewGuid()) { UsePin = new Optional<bool?>(null) });

        Assert.True(valid.IsValid);
        Assert.True(untouched.IsValid);
        Assert.Contains(tooLong.Errors, e => string.Equals(e.PropertyName, "validity_days", StringComparison.Ordinal));
        Assert.Contains(badFlag.Errors, e => string.Equals(e.PropertyName, "use_pin", StringComparison.Ordinal));
    }

    [Fact]
    public async Task ConvertInvoiceValidator_ExcludesZeroAndOverOneHundredPercent()
    {
        var validator = new ConvertCpqQuoteToInvoiceCommandValidator();

        var none = await validator.ValidateAsync(new ConvertCpqQuoteToInvoiceCommand(Guid.NewGuid()));
        var half = await validator.ValidateAsync(new ConvertCpqQuoteToInvoiceCommand(Guid.NewGuid()) { DownPaymentPercent = new Optional<decimal?>(50m) });
        var zero = await validator.ValidateAsync(new ConvertCpqQuoteToInvoiceCommand(Guid.NewGuid()) { DownPaymentPercent = new Optional<decimal?>(0m) });
        var over = await validator.ValidateAsync(new ConvertCpqQuoteToInvoiceCommand(Guid.NewGuid()) { DownPaymentPercent = new Optional<decimal?>(100.5m) });

        Assert.True(none.IsValid);
        Assert.True(half.IsValid);
        Assert.False(zero.IsValid);
        Assert.False(over.IsValid);
    }
}
