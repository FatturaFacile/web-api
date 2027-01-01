// <copyright file="SupplierOverrideHandlers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Grants, revokes and lists the emergency overrides.</summary>
/// <param name="store">The records.</param>
/// <param name="gate">The role gate.</param>
/// <param name="activity">The activity log.</param>
/// <param name="context">The context.</param>
public sealed class SupplierOverrideHandlers(
    SupplierComplianceStore store,
    SupplierPortalGate gate,
    SupplierActivityRecorder activity,
    SupplierPortalContext context)
    : IRequestHandler<ListComplianceOverridesQuery, GridPagedResult<ComplianceOverrideDto>>,
      IRequestHandler<GrantComplianceOverrideCommand, ComplianceOverrideDto>,
      IRequestHandler<RevokeComplianceOverrideCommand, ComplianceOverrideDto>
{
    /// <inheritdoc/>
    public Task<GridPagedResult<ComplianceOverrideDto>> Handle(ListComplianceOverridesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        var now = context.Now;
        var query = store.Overrides.Query();
        if (request.SupplierId is { } supplierId)
        {
            query = query.Where(o => o.SupplierId == supplierId);
        }

        if (request.Active)
        {
            query = query.Where(o => o.RevokedAt == null && o.ExpiresAt > now);
        }

        return context.Paging.PageAsync<SupplierComplianceOverride, ComplianceOverrideDto>(
            query.OrderByDescending(o => o.CreatedAt).ThenByDescending(o => o.Id),
            request.Page,
            request.PerPage,
            rows => Task.FromResult<IReadOnlyList<ComplianceOverrideDto>>([.. rows.Select(o => SupplierDossierBuilder.ToDto(o, now))]),
            cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ComplianceOverrideDto> Handle(GrantComplianceOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<ComplianceOverrideDto> Handle(RevokeComplianceOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ComplianceOverrideDto> HandleCoreAsync(GrantComplianceOverrideCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireOverrideAsync(cancellationToken).ConfigureAwait(false);
        var input = request.Input;
        var supplier = await store.Suppliers.GetByIdAsync(input.SupplierId, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("supplier");
        var now = context.Now;
        var expires = input.ExpiresAt.UtcDateTime;
        if (expires <= now)
        {
            throw SupplierPortalErrors.Invalid("override_expiry_in_past", "expires_at", "The override must end in the future.");
        }

        if (expires > now.AddDays(ComplianceScopes.OverrideMaxDays))
        {
            throw SupplierPortalErrors.Invalid("override_expiry_too_far", "expires_at", $"An override lasts at most {ComplianceScopes.OverrideMaxDays} days.");
        }

        var value = new SupplierComplianceOverride
        {
            SupplierId = supplier.Id,
            Scope = input.Scope,
            Reason = input.Reason.Trim(),
            GrantedBy = context.UserId ?? Guid.Empty,
            GrantedAt = now,
            ExpiresAt = expires,
        };
        await store.Overrides.AddAsync(value, cancellationToken).ConfigureAwait(false);
        await activity.BuyerAsync(supplier.Id, "COMPLIANCE_OVERRIDE_GRANTED", "compliance_override", value.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierDossierBuilder.ToDto(value, now);
    }

    private async Task<ComplianceOverrideDto> HandleCoreAsync(RevokeComplianceOverrideCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireOverrideAsync(cancellationToken).ConfigureAwait(false);
        var value = await store.Overrides.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("override");
        if (value.RevokedAt is not null)
        {
            throw new ConflictException("supplier_override_already_revoked", "The override has already been revoked.");
        }

        value.RevokedAt = context.Now;
        value.RevokedBy = context.UserId;
        value.RevokeReason = string.IsNullOrWhiteSpace(request.Reason) ? null : request.Reason.Trim();
        store.Overrides.Update(value);
        await activity.BuyerAsync(value.SupplierId, "COMPLIANCE_OVERRIDE_REVOKED", "compliance_override", value.Id, cancellationToken).ConfigureAwait(false);
        _ = await context.UnitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return SupplierDossierBuilder.ToDto(value, context.Now);
    }
}
