// <copyright file="CustomsDeclarationNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs;

/// <summary>Takes the next trader declaration number of the company; call it inside a transaction.</summary>
/// <param name="sequence">The document series.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomsDeclarationNumbering(IDocumentSequence sequence, IDateTimeProvider clock)
{
    /// <summary>Reserves a number.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAsync(CancellationToken cancellationToken) => NextCoreAsync(cancellationToken);

    private async Task<string> NextCoreAsync(CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.CustomsDeclaration, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
        return number.Number;
    }
}
