// <copyright file="InitiateQuoteSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quoting.Common;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Domain.Quoting;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Quoting.Signing;

/// <summary>
/// Handles <see cref="InitiateQuoteSignatureCommand"/> (Laravel "InitiateQuoteSignatureHandler"): an envelope is opened for the
/// signature level of the quote with the consent of the signer, and the provider of the level starts the signature.
/// </summary>
/// <param name="gate">The door of the portal.</param>
/// <param name="providers">The signature providers.</param>
/// <param name="envelopes">The signature envelopes.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InitiateQuoteSignatureCommandHandler(
    PublicQuoteGate gate,
    QuoteSignatureProviders providers,
    IRepository<CpqSignatureEnvelope> envelopes,
    QuoteAuditTrail audit,
    IUnitOfWork unitOfWork) : IRequestHandler<InitiateQuoteSignatureCommand, QuoteSignatureStepDto>
{
    /// <inheritdoc/>
    public Task<QuoteSignatureStepDto> Handle(InitiateQuoteSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string? FirstFilled(string? preferred, string? fallback) => string.IsNullOrWhiteSpace(preferred) ? fallback : preferred;

    private async Task<QuoteSignatureStepDto> HandleCoreAsync(InitiateQuoteSignatureCommand command, CancellationToken cancellationToken)
    {
        var quote = await gate.ResolveAsync(command.Token, command.Session, allowClosed: false, cancellationToken).ConfigureAwait(false);
        var provider = providers.For(quote.SignatureLevel);
        var envelope = new CpqSignatureEnvelope(quote.Id, quote.SignatureLevel, provider.Provider, command.SignerName!);
        envelope.AssignTenant(quote.TenantId);
        envelope.SetSigner(command.SignerRole, FirstFilled(command.SignerEmail, quote.CustomerEmail), FirstFilled(command.SignerPhone, quote.CustomerPhone));
        envelope.ChooseOtpChannel(string.IsNullOrEmpty(command.OtpChannel) ? NativeOtpSignatureProvider.Email : command.OtpChannel);
        envelope.RecordConsent(command.IpAddress, command.UserAgent);
        await envelopes.AddAsync(envelope, cancellationToken).ConfigureAwait(false);

        var step = await provider.InitiateAsync(quote, envelope, cancellationToken).ConfigureAwait(false);
        _ = await audit.RecordAsync(
            quote,
            "signature_initiated",
            command.SignerName,
            command.IpAddress,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["envelope_id"] = envelope.Id, ["level"] = quote.SignatureLevel, ["provider"] = provider.Provider },
            cancellationToken).ConfigureAwait(false);
        if (step.OtpSent == true)
        {
            _ = await audit.RecordAsync(quote, "otp_sent", command.SignerName, command.IpAddress, new Dictionary<string, object?>(StringComparer.Ordinal) { ["channel"] = step.Channel }, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return step;
    }
}
