// <copyright file="IDocumentSequence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// Reserves the next gapless number of a document type for the active tenant and a fiscal year (Laravel
/// "DocumentNumberingService").
/// </summary>
public interface IDocumentSequence
{
    /// <summary>
    /// Reserves the next number. The reservation belongs to the active transaction: when the caller rolls back, the
    /// number is handed out again.
    /// </summary>
    /// <param name="documentType">The document type (see "DocumentTypes").</param>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reserved number.</returns>
    public Task<DocumentNumber> NextAsync(string documentType, int fiscalYear, CancellationToken cancellationToken);
}
