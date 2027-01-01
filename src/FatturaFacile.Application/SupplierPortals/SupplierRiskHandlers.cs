// <copyright file="SupplierRiskHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Supplier checks and risk flags.</summary>
/// <param name="checks">The checks.</param>
/// <param name="profiles">The risk flags.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="documents">The documents.</param>
/// <param name="onboardings">The onboardings.</param>
/// <param name="risk">The evaluator.</param>
/// <param name="activity">The activity recorder.</param>
/// <param name="context">The acting user, clock and paging.</param>
public sealed class SupplierRiskHandlers(
    IRepository<SupplierCheck> checks,
    IRepository<SupplierRiskProfile> profiles,
    IRepository<Supplier> suppliers,
    IRepository<SupplierDocumentSubmission> documents,
    IRepository<SupplierPortalOnboarding> onboardings,
    SupplierRiskEvaluator risk,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListSupplierChecksQuery, GridPagedResult<SupplierCheckDto>>,
      IRequestHandler<RecordSupplierCheckCommand, SupplierCheckDto>,
      IRequestHandler<ListSupplierRisksQuery, GridPagedResult<SupplierRiskProfileDto>>,
      IRequestHandler<GetSupplierRiskQuery, SupplierRiskDetailDto>,
      IRequestHandler<RecalculateSupplierRisksCommand, int>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<SupplierCheckDto>> Handle(ListSupplierChecksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = checks.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(c => c.SupplierId == supplierId);
        }

        if (!string.IsNullOrWhiteSpace(request.CheckType))
        {
            query = query.Where(c => c.CheckType == request.CheckType);
        }

        if (!string.IsNullOrWhiteSpace(request.Result))
        {
            query = query.Where(c => c.Result == request.Result);
        }

        return context.Paging.PageAsync<SupplierCheck, SupplierCheckDto>(
            query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<SupplierCheckDto>>([.. rows.Select(SupplierRiskEvaluator.ToDto)]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierCheckDto> Handle(RecordSupplierCheckCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecordAsync(request.Input, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<GridPagedResult<SupplierRiskProfileDto>> Handle(ListSupplierRisksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var query = profiles.Query();
        if (!string.IsNullOrWhiteSpace(request.Level))
        {
            query = query.Where(p => p.Level == request.Level);
        }

        if (!string.IsNullOrWhiteSpace(request.MinLevel))
        {
            var levels = SupplierPortalVocabulary.RiskLevels.SkipWhile(l => !string.Equals(l, request.MinLevel, StringComparison.Ordinal)).ToList();
            query = query.Where(p => levels.Contains(p.Level));
        }

        return context.Paging.PageAsync<SupplierRiskProfile, SupplierRiskProfileDto>(
            query.OrderByDescending(p => p.Score).ThenBy(p => p.SupplierId),
            request.Page,
            request.PerPage,
            async rows =>
            {
                var ids = rows.Select(r => r.SupplierId).ToList();
                var names = (await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id, s => s.CompanyName);
                return [.. rows.Select(r => SupplierRiskEvaluator.ToDto(r, names.GetValueOrDefault(r.SupplierId)))];
            },
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<SupplierRiskDetailDto> Handle(GetSupplierRiskQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return DetailAsync(request.SupplierId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> Handle(RecalculateSupplierRisksCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RecalculateAsync(cancellationToken);
    }

    private async Task<Supplier> SupplierAsync(Guid id, CancellationToken cancellationToken) =>
        await suppliers.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");

    private async Task<SupplierCheckDto> RecordAsync(SupplierCheckInput input, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(input.SupplierId ?? Guid.Empty, cancellationToken).ConfigureAwait(false);
        var pending = string.Equals(input.Result, SupplierPortalVocabulary.Pending, StringComparison.Ordinal);
        var check = new SupplierCheck
        {
            SupplierId = supplier.Id,
            CheckType = input.CheckType ?? string.Empty,
            Result = input.Result ?? string.Empty,
            CheckedAt = input.CheckedAt ?? (pending ? null : DateOnly.FromDateTime(context.Now)),
            ValidUntil = input.ValidUntil,
            Notes = input.Notes,
            CheckedBy = context.UserId,
        };
        check.AssignTenant(supplier.TenantId);
        await checks.AddAsync(check, cancellationToken).ConfigureAwait(false);
        _ = await risk.EvaluateAsync(supplier, check, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "SUPPLIER_CHECK_RECORDED", "check", check.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierRiskEvaluator.ToDto(check);
    }

    private async Task<SupplierRiskDetailDto> DetailAsync(Guid supplierId, CancellationToken cancellationToken)
    {
        var supplier = await SupplierAsync(supplierId, cancellationToken).ConfigureAwait(false);
        var profile = await risk.EvaluateAsync(supplier, pending: null, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var latest = await risk.LatestChecksAsync(supplier.Id, pending: null, cancellationToken).ConfigureAwait(false);
        return new SupplierRiskDetailDto(SupplierRiskEvaluator.ToDto(profile, supplier.CompanyName), [.. latest.Select(SupplierRiskEvaluator.ToDto)]);
    }

    private async Task<int> RecalculateAsync(CancellationToken cancellationToken)
    {
        var ids = (await onboardings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(o => o.SupplierId)
            .Concat((await documents.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(d => d.SupplierId))
            .Concat((await checks.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false)).Select(c => c.SupplierId))
            .Distinct()
            .ToList();
        var found = await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        foreach (var supplier in found)
        {
            _ = await risk.EvaluateAsync(supplier, pending: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return found.Count;
    }
}
