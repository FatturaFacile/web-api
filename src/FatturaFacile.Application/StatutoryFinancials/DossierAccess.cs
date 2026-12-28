// <copyright file="DossierAccess.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Finds dossiers and their fiscal years.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="years">The fiscal years.</param>
public sealed class DossierAccess(IRepository<StatutoryDossier> dossiers, IRepository<FiscalYear> years)
{
    /// <summary>Gets a dossier.</summary>
    /// <param name="id">The dossier identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored dossier.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the dossier does not exist.</exception>
    public async Task<StatutoryDossier> GetAsync(Guid id, CancellationToken cancellationToken) =>
        (await dossiers.ListAsync(d => d.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw StatutoryErrors.DossierNotFound();

    /// <summary>Gets a dossier that can still be changed.</summary>
    /// <param name="id">The dossier identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored dossier.</returns>
    /// <exception cref="Domain.Exceptions.ConflictException">When the dossier is locked or filed.</exception>
    public async Task<StatutoryDossier> EditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var dossier = await GetAsync(id, cancellationToken).ConfigureAwait(false);
        return StatutoryVocabulary.IsEditable(dossier.Status) ? dossier : throw StatutoryErrors.DossierLocked(dossier.Status);
    }

    /// <summary>Gets a fiscal year.</summary>
    /// <param name="id">The year identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The fiscal year.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the year does not exist.</exception>
    public async Task<FiscalYear> YearAsync(Guid id, CancellationToken cancellationToken) =>
        (await years.ListAsync(y => y.Id == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw StatutoryErrors.FiscalYearNotFound();

    /// <summary>Gets what the statements of a dossier are built from.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="standard">The standard to build with; the dossier's when <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request.</returns>
    public Task<StatementRequest> RequestAsync(StatutoryDossier dossier, string? standard, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return RequestCoreAsync(dossier, standard, cancellationToken);
    }

    private static Dictionary<string, decimal> CogsShares(string? options)
    {
        var shares = new Dictionary<string, decimal>(StringComparer.Ordinal);
        if (!string.IsNullOrWhiteSpace(options) && (JsonNode.Parse(options) as JsonObject)?["cogs_allocation"] is JsonObject allocation)
        {
            foreach (var (name, value) in allocation)
            {
                shares[name] = SfMoney.Parse(value?.ToString());
            }
        }

        return shares;
    }

    private async Task<StatementRequest> RequestCoreAsync(StatutoryDossier dossier, string? standard, CancellationToken cancellationToken)
    {
        var year = await YearAsync(dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var comparative = dossier.ComparativePriorYearId is { } prior
            ? await YearAsync(prior, cancellationToken).ConfigureAwait(false)
            : null;
        var chosen = standard ?? dossier.AccountingStandard;
        return new StatementRequest(chosen, dossier.IncomeStatementMethod, StatutoryStandards.Scale(dossier.RoundingMode), year, comparative, CogsShares(dossier.OptionsJson));
    }
}
