// <copyright file="DossierStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>Saves a new enforcement dossier: numbers it, stamps it and saves it so that it has its identifier.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="numbering">The numbering.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DossierStore(IRepository<DunningDossier> dossiers, DossierNumbering numbering, IDateTimeProvider clock, IUnitOfWork unitOfWork)
{
    /// <summary>Adds the dossier and saves it.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="asOf">The day of the dossier, which gives the year of its number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the dossier is saved.</returns>
    public Task AddAsync(DunningDossier dossier, DateOnly asOf, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return AddCoreAsync(dossier, asOf, cancellationToken);
    }

    /// <summary>Saves the changes.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are saved.</returns>
    public async Task SaveAsync(CancellationToken cancellationToken) => _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    private async Task AddCoreAsync(DunningDossier dossier, DateOnly asOf, CancellationToken cancellationToken)
    {
        dossier.Number = await numbering.NextAsync(asOf.Year, cancellationToken).ConfigureAwait(false);
        dossier.GeneratedAt = clock.UtcNow;
        await dossiers.AddAsync(dossier, cancellationToken).ConfigureAwait(false);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
    }
}
