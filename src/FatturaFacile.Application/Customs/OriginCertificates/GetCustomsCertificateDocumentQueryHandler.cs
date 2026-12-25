// <copyright file="GetCustomsCertificateDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Documents;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using MediatR;
using ITabularPdfRenderer = FatturaFacile.Application.Common.Interfaces.ITabularPdfRenderer;

namespace FatturaFacile.Application.Customs.OriginCertificates;

/// <summary>Handles <see cref="GetCustomsCertificateDocumentQuery"/>.</summary>
/// <param name="store">The certificates.</param>
/// <param name="certificates">The certificate repository.</param>
/// <param name="pdf">The PDF renderer.</param>
public sealed class GetCustomsCertificateDocumentQueryHandler(CustomsCertificateStore store, IRepository<CustomsOriginCertificate> certificates, ITabularPdfRenderer pdf)
    : IRequestHandler<GetCustomsCertificateDocumentQuery, CustomsFile>
{
    /// <inheritdoc/>
    public Task<CustomsFile> Handle(GetCustomsCertificateDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CustomsFile> HandleCoreAsync(GetCustomsCertificateDocumentQuery request, CancellationToken cancellationToken)
    {
        var pair = request.Language ?? CustomsDocumentLabels.DefaultPair;
        if (!CustomsDocumentLabels.Pairs.ContainsKey(pair))
        {
            throw RequestValidationException.ForField("language", "The selected language is invalid.");
        }

        var certificate = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var lines = await store.LinesAsync(certificate.Id, cancellationToken).ConfigureAwait(false);
        var replaced = certificate.ReplacesId is { } old
            ? (await certificates.GetByIdAsync(old, cancellationToken).ConfigureAwait(false))?.CertificateNumber
            : null;
        var bytes = await pdf.RenderAsync(CustomsCertificateDocument.Build(certificate, lines, replaced, pair), firstPage: 1, cancellationToken).ConfigureAwait(false);
        return new CustomsFile(bytes, "application/pdf", certificate.CertificateNumber + ".pdf");
    }
}
