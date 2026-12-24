// <copyright file="CustomsDossierOpener.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Customs.Dossiers;

/// <summary>Numbers and adds a new dossier; call it inside a transaction.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="sequence">The document series.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomsDossierOpener(IRepository<CustomsDossier> dossiers, IDocumentSequence sequence, IDateTimeProvider clock)
{
    /// <summary>Gives the dossier its number and adds it as open.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task OpenAsync(CustomsDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return OpenCoreAsync(dossier, cancellationToken);
    }

    private async Task OpenCoreAsync(CustomsDossier dossier, CancellationToken cancellationToken)
    {
        var number = await sequence.NextAsync(DocumentTypes.CustomsDossier, clock.UtcNow.Year, cancellationToken).ConfigureAwait(false);
        dossier.DossierNumber = number.Number;
        dossier.Status = CustomsDossierStatuses.Open;
        await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
    }
}
