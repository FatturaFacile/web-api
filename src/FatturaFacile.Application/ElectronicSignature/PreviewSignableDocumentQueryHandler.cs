// <copyright file="PreviewSignableDocumentQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.ElectronicSignature;

/// <summary>Handles <see cref="PreviewSignableDocumentQuery"/>.</summary>
/// <param name="documents">The sources of the business documents.</param>
public sealed class PreviewSignableDocumentQueryHandler(SignableDocumentRegistry documents)
    : IRequestHandler<PreviewSignableDocumentQuery, SignatureFile>
{
    /// <inheritdoc/>
    public Task<SignatureFile> Handle(PreviewSignableDocumentQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SignatureFile> HandleCoreAsync(PreviewSignableDocumentQuery request, CancellationToken cancellationToken)
    {
        var locale = (LocaleCode.ResolveBestMatch(request.Locale) ?? LocaleCode.ResolveBestMatch(CultureInfo.CurrentUICulture.Name) ?? LocaleCode.Default).Value;
        var document = await documents.FindAsync(request.SignableType!, request.SignableId!.Value, locale, cancellationToken).ConfigureAwait(false);
        return new SignatureFile(document.Content, SignatureDocuments.ContentType(document.Format), document.FileName);
    }
}
