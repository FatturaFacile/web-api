// <copyright file="CompleteQuoteSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Handles <see cref="CompleteQuoteSignatureCommand"/> (Laravel "CompleteQuoteSignatureHandler::handle"): an envelope already signed
/// only answers with the summary, so that the confirmation can be repeated; otherwise the provider verifies the code and the quote
/// is accepted.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="providers">The signature providers.</param>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="finalizer">The closing of a signature.</param>
public sealed class CompleteQuoteSignatureCommandHandler(
    PublicQuoteGate gate,
    QuoteSignatureProviders providers,
    IRepository<CpqSignatureEnvelope> envelopes,
    QuoteSignatureFinalizer finalizer) : IRequestHandler<CompleteQuoteSignatureCommand, QuoteSignatureSummaryDto>
{
    /// <inheritdoc/>
    public Task<QuoteSignatureSummaryDto> Handle(CompleteQuoteSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<QuoteSignatureSummaryDto> HandleCoreAsync(CompleteQuoteSignatureCommand command, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(command.Token, command.Session, allowClosed: true, cancellationToken).ConfigureAwait(false);
        var envelopeId = Guid.Parse(command.EnvelopeId!);
        var envelope = await envelopes.GetByIdAsync(envelopeId, cancellationToken).ConfigureAwait(false);
        if (envelope is null || envelope.QuoteId != quote.Id)
        {
            throw QuotingErrors.Envelope();
        }

        if (string.Equals(envelope.Status, CpqSignatureEnvelope.Completed, StringComparison.Ordinal))
        {
            return QuoteSignatureFinalizer.Summary(quote);
        }

        var metadata = await providers.For(envelope.Level).VerifyAsync(envelope, new QuoteSignatureProof(Otp: command.Otp), cancellationToken).ConfigureAwait(false);
        return await finalizer.FinalizeAsync(quote, envelope, metadata, command.IpAddress, command.UserAgent, cancellationToken).ConfigureAwait(false);
    }
}
