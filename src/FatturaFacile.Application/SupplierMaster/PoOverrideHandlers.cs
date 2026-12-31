// <copyright file="PoOverrideHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierMaster;
using MediatR;

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The eligibility of a supplier and the overrides of its blocks.</summary>
/// <param name="suppliers">The supplier access.</param>
/// <param name="evaluator">The evaluator.</param>
/// <param name="overrides">The overrides.</param>
/// <param name="vault">The vault (today).</param>
/// <param name="access">The role gate.</param>
/// <param name="audit">The audit ledger.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PoOverrideHandlers(
    SupplierAccess suppliers,
    SupplierComplianceEvaluator evaluator,
    IRepository<SupplierPoOverride> overrides,
    SupplierVault vault,
    SupplierMasterAccess access,
    SupplierComplianceAudit audit,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
    : IRequestHandler<GetPoEligibilityQuery, PoEligibilityDto>,
      IRequestHandler<ListPoOverridesQuery, IReadOnlyList<PoOverrideDto>>,
      IRequestHandler<GrantPoOverrideCommand, PoOverrideDto>,
      IRequestHandler<RevokePoOverrideCommand, PoOverrideDto>
{
    /// <inheritdoc/>
    public Task<PoEligibilityDto> Handle(GetPoEligibilityQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GetPoEligibilityCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PoOverrideDto>> Handle(ListPoOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return ListPoOverridesCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PoOverrideDto> Handle(GrantPoOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return GrantPoOverrideCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PoOverrideDto> Handle(RevokePoOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RevokePoOverrideCoreAsync(request, cancellationToken);
    }

    private async Task RecordAsync(string action, SupplierPoOverride row, CancellationToken cancellationToken)
    {
        var values = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["supplier_id"] = row.SupplierId,
            ["actions"] = row.Actions,
            ["reason"] = row.Reason,
            ["valid_until"] = row.ValidUntil,
        };
        await audit.RecordAsync(action, nameof(SupplierPoOverride), row.Id, values, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<PoEligibilityDto> GetPoEligibilityCoreAsync(GetPoEligibilityQuery request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        return await evaluator.EvaluateAsync(supplier, request.Stage ?? SupplierMasterRules.IssueStage, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<PoOverrideDto>> ListPoOverridesCoreAsync(ListPoOverridesQuery request, CancellationToken cancellationToken)
    {
        var supplier = await suppliers.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var id = supplier.Id;
        var rows = await overrides.ListAsync(o => o.SupplierId == id, cancellationToken).ConfigureAwait(false);
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        return [.. rows.OrderByDescending(o => o.CreatedAt).Select(o => PoOverrideDto.From(o, today))];
    }

    private async Task<PoOverrideDto> GrantPoOverrideCoreAsync(GrantPoOverrideCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync("override", cancellationToken).ConfigureAwait(false);
        var supplier = await suppliers.RequireAsync(request.SupplierId, cancellationToken).ConfigureAwait(false);
        var today = await vault.TodayAsync(cancellationToken).ConfigureAwait(false);
        if (request.ValidUntil < today)
        {
            throw ProcurementErrors.RuleViolation("valid_until", "The override cannot end in the past.");
        }

        var granted = new SupplierPoOverride
        {
            SupplierId = supplier.Id,
            Actions = string.Join(',', request.Actions!),
            Reason = request.Reason!.Trim(),
            ValidUntil = request.ValidUntil,
            GrantedBy = currentUser.UserId,
        };
        await overrides.AddAsync(granted, cancellationToken).ConfigureAwait(false);
        await RecordAsync("SUPPLIER_PO_OVERRIDE_GRANTED", granted, cancellationToken).ConfigureAwait(false);
        return PoOverrideDto.From(granted, today);
    }

    private async Task<PoOverrideDto> RevokePoOverrideCoreAsync(RevokePoOverrideCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync("override", cancellationToken).ConfigureAwait(false);
        var existing = await overrides.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierMasterErrors.OverrideMissing();
        if (existing.RevokedAt is null)
        {
            existing.RevokedAt = clock.UtcNow;
            existing.RevokedBy = currentUser.UserId;
            overrides.Update(existing);
            await RecordAsync("SUPPLIER_PO_OVERRIDE_REVOKED", existing, cancellationToken).ConfigureAwait(false);
        }

        return PoOverrideDto.From(existing, await vault.TodayAsync(cancellationToken).ConfigureAwait(false));
    }
}
