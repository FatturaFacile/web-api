// <copyright file="ICustomPrintTemplateStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields.Printing;

/// <summary>The reads of the print templates that must also see deleted rows.</summary>
public interface ICustomPrintTemplateStore
{
    /// <summary>Gets the codes a company has used for a document type, deleted templates included.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="documentType">The document type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The codes.</returns>
    public Task<IReadOnlyList<string>> UsedCodesAsync(Guid? tenantId, string documentType, CancellationToken cancellationToken);
}
