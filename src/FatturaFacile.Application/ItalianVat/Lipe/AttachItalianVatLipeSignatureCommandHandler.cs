// <copyright file="AttachItalianVatLipeSignatureCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.ItalianVat;
using MediatR;

namespace FatturaFacile.Application.ItalianVat.Lipe;

/// <summary>
/// Verifies the signature against the exact content of the file and records the outcome.
/// </summary>
/// <param name="store">The store.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="clock">The clock.</param>
public sealed class AttachItalianVatLipeSignatureCommandHandler(ItalianVatLipeStore store, IItalianVatSignatureVerifier verifier, IDateTimeProvider clock)
    : IRequestHandler<AttachItalianVatLipeSignatureCommand, ItalianVatLipeDto>
{
    /// <inheritdoc />
    public Task<ItalianVatLipeDto> Handle(AttachItalianVatLipeSignatureCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ItalianVatLipeDto> HandleCoreAsync(AttachItalianVatLipeSignatureCommand command, CancellationToken cancellationToken)
    {
        var communication = await store.FindAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (communication.Status is not (ItalianVatLipeStatuses.Validated or ItalianVatLipeStatuses.FileSigned or ItalianVatLipeStatuses.Ready))
        {
            throw ItalianVatRefusals.LipeNotSignable(communication.Status);
        }

        var content = Encoding.UTF8.GetBytes(communication.XmlContent ?? string.Empty);
        if (!verifier.Verify(content, command.Signature!, command.Certificate!, clock.UtcNow))
        {
            communication.RejectSignature();
            await store.SaveAsync(communication, cancellationToken).ConfigureAwait(false);
            throw ItalianVatRefusals.LipeSignatureInvalid();
        }

        communication.Sign(Convert.ToHexStringLower(SHA256.HashData(content)), verifier.Fingerprint(command.Certificate!), clock.UtcNow);
        await store.SaveAsync(communication, cancellationToken).ConfigureAwait(false);
        return ItalianVatLipePresenter.Present(communication);
    }
}
