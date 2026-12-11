// <copyright file="QuotingPortalHarness.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Issuing;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Domain.Quoting;
using MediatR;
using Microsoft.Extensions.Options;

namespace FatturaFacile.UnitTests.TestDoubles;

/// <summary>
/// The customer portal of the quoting module wired over the in-memory repositories of <see cref="QuotingHarness"/>.
/// </summary>
public sealed class QuotingPortalHarness
{
    public QuotingPortalHarness()
    {
        Quoting.Hasher.Setup(h => h.Verify(It.IsAny<string>(), It.IsAny<string>())).Returns<string, string>((plain, encoded) => string.Equals(encoded, "hash:" + plain, StringComparison.Ordinal));
        Quoting.UnitOfWork.Setup(u => u.SaveChangesAsync(It.IsAny<CancellationToken>())).ReturnsAsync(1);
        Quoting.Tenants.Setup(t => t.SetTenant(It.IsAny<Guid?>()));
        Options = Microsoft.Extensions.Options.Options.Create(new QuotingOptions
        {
            PortalUrl = "https://portal.test/proposals/",
            DefaultValidityDays = 30,
            Tsp = new QuotingTspOptions { Provider = "acme-tsp", WebhookSecret = "tsp-secret", CeremonyUrl = "https://tsp.test/sign" },
        });
        Gate = new PublicQuoteGate(new InMemoryCrossTenantReader<CpqQuote>(Quoting.Quotes), Quoting.Quotes, Quoting.Tenants.Object, Quoting.Clock.Object, Quoting.Hasher.Object, Sessions, Options);
        Otp = new NativeOtpSignatureProvider(Quoting.Hasher.Object, Sender, Quoting.Clock.Object, Quoting.Envelopes, Quoting.UnitOfWork.Object, Options);
        Tsp = new QualifiedTspSignatureProvider(Quoting.Envelopes, Options);
        Providers = new QuoteSignatureProviders(Otp, Tsp);
        Documents = new QuoteDocumentWriter(Store, Quoting.Events, Quoting.Audit);
        Finalizer = new QuoteSignatureFinalizer(Quoting.Quotes, Quoting.Envelopes, Documents, Quoting.Audit, Mediator.Object, Quoting.Clock.Object, Quoting.UnitOfWork.Object);
    }

    public QuotingHarness Quoting { get; } = new();

    public FakeProposalSessionStore Sessions { get; } = new();

    public FakeQuoteDocumentStore Store { get; } = new();

    public CapturingOtpSender Sender { get; } = new();

    public Mock<ISender> Mediator { get; } = new();

    public IOptions<QuotingOptions> Options { get; }

    public PublicQuoteGate Gate { get; }

    public NativeOtpSignatureProvider Otp { get; }

    public QualifiedTspSignatureProvider Tsp { get; }

    public QuoteSignatureProviders Providers { get; }

    public QuoteDocumentWriter Documents { get; }

    public QuoteSignatureFinalizer Finalizer { get; }

    /// <summary>
    /// Adds a quote with a mandatory line, an optional line and two alternatives, issues it and returns it with its token.
    /// </summary>
    /// <param name="pin">Whether the proposal is protected by a PIN.</param>
    /// <param name="level">The signature level.</param>
    /// <param name="withDestination">Whether the quote has an email and a phone for the one-time code.</param>
    /// <param name="autoConvertTarget">The conversion target the quote asks for when accepted, if any.</param>
    /// <param name="withContact">Whether the quote has a customer record.</param>
    /// <returns>The sent quote, the token of its link, the PIN and its lines.</returns>
    public async Task<SentProposal> SendAsync(bool pin = false, string level = CpqSignatureLevels.SesOtp, bool withDestination = true, string? autoConvertTarget = null, bool withContact = false)
    {
        var quote = Quoting.AddQuote();
        quote.SetHeader(quote.ToHeader() with
        {
            CustomerName = "Acme SA",
            CustomerEmail = withDestination ? "buyer@acme.test" : null,
            CustomerPhone = withDestination ? "+41790000000" : null,
            SignatureLevel = level,
            AutoConvert = autoConvertTarget is not null,
            AutoConvertTarget = autoConvertTarget,
            ContactId = withContact ? Guid.NewGuid() : null,
        });
        var mandatory = Quoting.AddLine(quote, "Server", quantity: 2m, price: 100m, cost: 60m, tax: 10m, order: 0);
        var optional = Quoting.AddLine(quote, "Support", quantity: 1m, price: 50m, cost: 20m, tax: 10m, order: 1);
        optional.SetValues(new CpqQuoteLineValues { SelectionMode = CpqSelectionModes.Optional, IsDefaultSelected = false, Quantity = 1m, UnitPrice = 50m, UnitCost = 20m, TaxRate = 10m });
        var first = Quoting.AddLine(quote, "Plan A", price: 30m, order: 2);
        first.SetValues(new CpqQuoteLineValues { SelectionMode = CpqSelectionModes.AlternativeGroup, AlternativeGroup = "plan", IsDefaultSelected = true, Quantity = 1m, UnitPrice = 30m, UnitCost = 10m });
        var second = Quoting.AddLine(quote, "Plan B", price: 40m, order: 3);
        second.SetValues(new CpqQuoteLineValues { SelectionMode = CpqSelectionModes.AlternativeGroup, AlternativeGroup = "plan", IsDefaultSelected = false, Quantity = 1m, UnitPrice = 40m, UnitCost = 15m });

        var handler = new IssueCpqQuoteCommandHandler(
            Quoting.Quotes,
            Quoting.Sections,
            Quoting.Lines,
            Quoting.Audit,
            Quoting.Pricing.Documents,
            Quoting.Pricing.Guardrail,
            Quoting.Hasher.Object,
            Quoting.User.Object,
            Quoting.Clock.Object,
            Quoting.Options,
            Quoting.UnitOfWork.Object);
        var result = await handler.Handle(new IssueCpqQuoteCommand(quote.Id) { UsePin = new FatturaFacile.Application.Messaging.Optional<bool?>(pin) }, CancellationToken.None);
        return new SentProposal(quote, result.PortalToken!, result.Pin, mandatory, optional, first, second);
    }

    public sealed record SentProposal(CpqQuote Quote, string Token, string? Pin, CpqQuoteLine Mandatory, CpqQuoteLine Optional, CpqQuoteLine PlanA, CpqQuoteLine PlanB);
}
