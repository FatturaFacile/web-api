// <copyright file="XbrlSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Collects what the XBRL instance of a dossier is written from.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="notes">The notes.</param>
/// <param name="tenants">The tenants.</param>
public sealed class XbrlSources(DossierAccess access, IRepository<StatutoryNotes> notes, IRepository<Tenant> tenants)
{
    /// <summary>Gets the notes of a dossier.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notes, or <see langword="null"/>.</returns>
    public async Task<NotesDto?> NotesAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var workspace = (await notes.ListAsync(n => n.DossierId == dossierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return workspace is null ? null : NotesViews.ToDto(workspace);
    }

    /// <summary>Gets the source of the instance of a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The source.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">When the statements were not generated.</exception>
    public Task<XbrlSource> ReadAsync(StatutoryDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return ReadCoreAsync(dossier, cancellationToken);
    }

    private async Task<XbrlSource> ReadCoreAsync(StatutoryDossier dossier, CancellationToken cancellationToken)
    {
        var bundle = StatementStore.Read(dossier);
        var balance = StatutoryJson.Read<BalanceSheetStatementDto>(dossier.BalanceSheetJson)!;
        var income = StatutoryJson.Read<IncomeStatementStatementDto>(dossier.IncomeStatementJson)!;
        var cash = StatutoryJson.Read<CashFlowStatementDto>(dossier.CashFlowJson);
        var year = await access.YearAsync(dossier.FiscalYearId, cancellationToken).ConfigureAwait(false);
        var prior = dossier.ComparativePriorYearId is { } priorId
            ? await access.YearAsync(priorId, cancellationToken).ConfigureAwait(false)
            : null;
        var tenant = dossier.TenantId is { } tenantId
            ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false)
            : null;
        var workspace = await NotesAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        return new XbrlSource
        {
            Taxonomy = StatutoryStandards.For(dossier.AccountingStandard).Taxonomy,
            Scale = bundle.Scale,
            Identifier = tenant?.VatNumber ?? tenant?.FiscalCode ?? tenant?.UidNumber ?? dossier.TenantId?.ToString() ?? dossier.Id.ToString(),
            Year = year,
            PriorYear = prior,
            BalanceSheet = balance.Lines,
            IncomeStatement = income.Lines,
            CashFlow = cash?.Lines ?? [],
            Notes = workspace?.QuantitativeTables,
        };
    }
}
