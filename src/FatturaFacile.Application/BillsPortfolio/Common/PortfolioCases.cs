// <copyright file="PortfolioCases.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.CollectionRemittances;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.BillsPortfolio.Common;

/// <summary>
/// The open protest cases of an effect: what they charge, and how a collection or a renewal closes them.
/// </summary>
/// <param name="dossiers">The cases.</param>
/// <param name="receivables">The reopened receivables.</param>
public sealed class PortfolioCases(IRepository<ProtestDossier> dossiers, ReopenedReceivables receivables)
{
    /// <summary>Reads the reopened installments of a case.</summary>
    /// <param name="dossier">The case.</param>
    /// <returns>The installments.</returns>
    public static IReadOnlyList<Guid> ReopenedOf(ProtestDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return dossier.ReopenedInstallmentIds is { Length: > 0 } json ? JsonSerializer.Deserialize<List<Guid>>(json) ?? [] : [];
    }

    /// <summary>Gets the costs charged to the customer by the open cases.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The total.</returns>
    public async Task<decimal> OpenChargesAsync(Guid effectId, CancellationToken cancellationToken) =>
        (await OpenAsync(effectId, cancellationToken).ConfigureAwait(false)).Sum(d => d.TotalRechargedAmount);

    /// <summary>Closes the open cases and the receivables they reopened.</summary>
    /// <param name="effectId">The effect.</param>
    /// <param name="installmentStatus">Why the receivables close (see <see cref="ReopenedInstallment"/>).</param>
    /// <param name="date">The closing day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the cases are closed.</returns>
    public async Task CloseAsync(Guid effectId, string installmentStatus, DateOnly date, CancellationToken cancellationToken)
    {
        foreach (var dossier in await OpenAsync(effectId, cancellationToken).ConfigureAwait(false))
        {
            await receivables.CloseAsync(ReopenedOf(dossier), installmentStatus, cancellationToken).ConfigureAwait(false);
            dossier.MoveTo(RecoveryStatuses.Closed, date);
            dossiers.Update(dossier);
        }
    }

    private Task<IReadOnlyList<ProtestDossier>> OpenAsync(Guid effectId, CancellationToken cancellationToken) =>
        dossiers.ListAsync(d => d.PortfolioEffectId == effectId && d.RecoveryStatus != RecoveryStatuses.Closed, cancellationToken);
}
