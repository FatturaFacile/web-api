// <copyright file="DownloadEnvelopeQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CertifiedMail;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>Handles <see cref="DownloadEnvelopeQuery"/>.</summary>
/// <param name="messages">The messages.</param>
/// <param name="files">The envelope store.</param>
public sealed class DownloadEnvelopeQueryHandler(IRepository<CertifiedMessage> messages, ICertifiedMailFileStore files)
    : IRequestHandler<DownloadEnvelopeQuery, CertifiedMailFile>
{
    /// <inheritdoc/>
    public Task<CertifiedMailFile> Handle(DownloadEnvelopeQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CertifiedMailFile> HandleCoreAsync(DownloadEnvelopeQuery request, CancellationToken cancellationToken)
    {
        var message = await messages.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw CertifiedMailErrors.MessageNotFound();
        var (path, name, type) = request.Kind switch
        {
            "eml" => (message.EmlPath, "message.eml", "message/rfc822"),
            "postacert" => (message.PostacertPath, "postacert.eml", "message/rfc822"),
            "daticert" => (message.DaticertPath, "daticert.xml", "application/xml"),
            "signature" => (message.SignaturePath, "smime.p7s", "application/pkcs7-signature"),
            _ => throw CertifiedMailErrors.FileNotFound(),
        };
        var content = path is null ? null : await files.ReadAsync(path, cancellationToken).ConfigureAwait(false);
        return content is null ? throw CertifiedMailErrors.FileNotFound() : new CertifiedMailFile(content, type, name);
    }
}
