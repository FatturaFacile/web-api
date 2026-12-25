// <copyright file="DossierStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Reads, builds and locks the stored dossiers. Changes are saved by the caller.</summary>
/// <param name="dossiers">The dossiers.</param>
/// <param name="runs">The runs.</param>
/// <param name="builder">The builder.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DossierStore(
    IRepository<TransferPricingDossier> dossiers,
    IRepository<TransferPricingRun> runs,
    DossierBuilder builder,
    IDateTimeProvider clock,
    IMapper mapper)
{
    /// <summary>Gets a dossier.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">No such dossier.</exception>
    public async Task<TransferPricingDossier> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await dossiers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw TransferPricingErrors.DossierNotFound();

    /// <summary>Gets the dossier of a run, if any.</summary>
    /// <param name="runId">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier, or <see langword="null"/>.</returns>
    public async Task<TransferPricingDossier?> FindForRunAsync(Guid runId, CancellationToken cancellationToken)
    {
        var rows = await dossiers.ListAsync(d => d.RunId == runId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    /// <summary>Builds the dossier of a run, replacing the previous one unless it is locked.</summary>
    /// <param name="run">The run.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The new dossier.</returns>
    public Task<TransferPricingDossier> ReplaceForRunAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(run);
        return ReplaceForRunCoreAsync(run, cancellationToken);
    }

    /// <summary>Builds the dossier of a fiscal year over its invoiced runs.</summary>
    /// <param name="fiscalYear">The fiscal year.</param>
    /// <param name="persist">Whether to replace the stored one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The dossier; not stored when <paramref name="persist"/> is false.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.BusinessRuleViolationException">No invoiced run, or the dossier is locked.</exception>
    public async Task<TransferPricingDossier> ForFiscalYearAsync(int fiscalYear, bool persist, CancellationToken cancellationToken)
    {
        var invoiced = (await runs.ListAsync(r => r.FiscalYear == fiscalYear && r.Status == TransferPricingRunVocabulary.Invoiced, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.PeriodStart).ThenBy(r => r.RunCode, StringComparer.Ordinal).ToList();
        if (invoiced.Count == 0)
        {
            throw TransferPricingErrors.NoLedgerData();
        }

        var content = await builder.BuildAsync(invoiced, fiscalYear, cancellationToken).ConfigureAwait(false);
        var dossier = Create(content, fiscalYear, TransferPricingDossierVocabulary.FiscalYearScope, runId: null);
        if (persist)
        {
            await ReplaceAsync(
                await dossiers.ListAsync(d => d.FiscalYear == fiscalYear && d.Scope == TransferPricingDossierVocabulary.FiscalYearScope, cancellationToken).ConfigureAwait(false),
                dossier,
                cancellationToken).ConfigureAwait(false);
        }

        return dossier;
    }

    /// <summary>Locks a dossier with its approved run.</summary>
    /// <param name="dossier">The dossier.</param>
    public void Lock(TransferPricingDossier dossier)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        dossier.Status = TransferPricingDossierVocabulary.Locked;
        dossier.LockedAt = clock.UtcNow;
        dossier.Version++;
        dossiers.Update(dossier);
    }

    /// <summary>Records a verification; a locked dossier stays locked.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="userId">The verifier.</param>
    /// <param name="note">The note.</param>
    public void Verify(TransferPricingDossier dossier, Guid? userId, string? note)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        if (!string.Equals(dossier.Status, TransferPricingDossierVocabulary.Locked, StringComparison.Ordinal))
        {
            dossier.Status = TransferPricingDossierVocabulary.Verified;
        }

        dossier.VerifiedBy = userId;
        dossier.VerifiedAt = clock.UtcNow;
        dossier.VerificationNote = note;
        dossier.Version++;
        dossiers.Update(dossier);
    }

    /// <summary>Gets the view of a dossier.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<DossierDto> ViewAsync(TransferPricingDossier dossier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        return ViewCoreAsync(dossier, cancellationToken);
    }

    /// <summary>Gets the views of dossiers, with the codes of their runs.</summary>
    /// <param name="rows">The dossiers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<DossierDto>> ViewsAsync(IReadOnlyList<TransferPricingDossier> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return ViewsCoreAsync(rows, cancellationToken);
    }

    private static void EnsureUnlocked(IReadOnlyList<TransferPricingDossier> existing)
    {
        if (existing.Any(d => string.Equals(d.Status, TransferPricingDossierVocabulary.Locked, StringComparison.Ordinal)))
        {
            throw TransferPricingErrors.DossierLocked();
        }
    }

    private async Task<DossierDto> ViewCoreAsync(TransferPricingDossier dossier, CancellationToken cancellationToken)
    {
        var views = await ViewsCoreAsync([dossier], cancellationToken).ConfigureAwait(false);
        return views[0];
    }

    private async Task<IReadOnlyList<DossierDto>> ViewsCoreAsync(IReadOnlyList<TransferPricingDossier> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Where(d => d.RunId is not null).Select(d => d.RunId!.Value).Distinct().ToList();
        var codes = ids.Count == 0
            ? []
            : (await runs.ListAsync(r => ids.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.RunCode);
        return [.. rows.Select(d => mapper.Map<DossierDto>(d) with { RunCode = d.RunId is { } id ? codes.GetValueOrDefault(id) : null })];
    }

    private async Task<TransferPricingDossier> ReplaceForRunCoreAsync(TransferPricingRun run, CancellationToken cancellationToken)
    {
        var runId = run.Id;
        var existing = await dossiers.ListAsync(d => d.RunId == runId, cancellationToken).ConfigureAwait(false);
        EnsureUnlocked(existing);
        var content = await builder.BuildAsync([run], run.FiscalYear, cancellationToken).ConfigureAwait(false);
        var dossier = Create(content, run.FiscalYear, TransferPricingDossierVocabulary.RunScope, runId);
        await ReplaceAsync(existing, dossier, cancellationToken).ConfigureAwait(false);
        return dossier;
    }

    private Task ReplaceAsync(IReadOnlyList<TransferPricingDossier> existing, TransferPricingDossier dossier, CancellationToken cancellationToken)
    {
        EnsureUnlocked(existing);
        foreach (var previous in existing)
        {
            dossiers.Remove(previous);
        }

        return dossiers.AddAsync(dossier, cancellationToken);
    }

    private TransferPricingDossier Create(DossierContent content, int fiscalYear, string scope, Guid? runId)
    {
        var italian = DossierJson.Write(content.ItCountryFile);
        var swiss = DossierJson.Write(content.ChEstvDossier);
        return new TransferPricingDossier
        {
            RunId = runId,
            FiscalYear = fiscalYear,
            Scope = scope,
            Status = TransferPricingDossierVocabulary.Generated,
            ItCountryFileJson = italian,
            ChEstvDossierJson = swiss,
            BenefitTestEvidenceJson = DossierJson.Write(content.Evidence),
            Checksum = DossierJson.Checksum(italian, swiss),
            GeneratedAt = clock.UtcNow,
        };
    }
}
