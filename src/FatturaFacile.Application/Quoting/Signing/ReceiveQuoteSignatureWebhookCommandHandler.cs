// <copyright file="ReceiveQuoteSignatureWebhookCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Handles <see cref="ReceiveQuoteSignatureWebhookCommand"/>: an unknown reference, an envelope that is not of a trust service
/// provider or a body that is not authentic answers 403; a callback already processed only answers with the summary, so that the
/// provider can retry safely.
/// </summary>
/// <param name="crossTenant">The reader that looks across companies.</param>
/// <param name="envelopes">The signature envelopes of the company.</param>
/// <param name="quotes">The quotes of the company.</param>
/// <param name="tenants">The company of the request.</param>
/// <param name="providers">The signature providers.</param>
/// <param name="finalizer">The closing of a signature.</param>
public sealed class ReceiveQuoteSignatureWebhookCommandHandler(
    ICrossTenantReader<CpqSignatureEnvelope> crossTenant,
    IRepository<CpqSignatureEnvelope> envelopes,
    IRepository<CpqQuote> quotes,
    ITenantProvider tenants,
    QuoteSignatureProviders providers,
    QuoteSignatureFinalizer finalizer) : IRequestHandler<ReceiveQuoteSignatureWebhookCommand, QuoteSignatureSummaryDto>
{
    /// <inheritdoc/>
    public Task<QuoteSignatureSummaryDto> Handle(ReceiveQuoteSignatureWebhookCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSignatureSummaryDto> HandleCoreAsync(ReceiveQuoteSignatureWebhookCommand command, CancellationToken cancellationToken)
    {
        var reference = command.Reference;
        var found = reference.Length == 0
            ? []
            : await crossTenant.ListAsync(e => e.ProviderReference == reference, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0 || string.Equals(found[0].Level, CpqSignatureLevels.SesOtp, StringComparison.Ordinal))
        {
            throw QuotingErrors.CallbackRejected();
        }

        tenants.SetTenant(found[0].TenantId);
        var envelope = await envelopes.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.CallbackRejected();
        var metadata = await providers.For(envelope.Level).VerifyAsync(envelope, new QuoteSignatureProof(Payload: command.Payload, Signature: command.Signature), cancellationToken).ConfigureAwait(false);
        var quote = await quotes.GetByIdAsync(envelope.QuoteId, cancellationToken).ConfigureAwait(false) ?? throw QuotingErrors.CallbackRejected();
        return string.Equals(envelope.Status, CpqSignatureEnvelope.Completed, StringComparison.Ordinal)
            ? QuoteSignatureFinalizer.Summary(quote)
            : await finalizer.FinalizeAsync(quote, envelope, metadata, command.IpAddress, userAgent: null, cancellationToken).ConfigureAwait(false);
    }
}
