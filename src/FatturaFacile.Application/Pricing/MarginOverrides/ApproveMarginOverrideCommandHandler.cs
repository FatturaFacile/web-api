// <copyright file="ApproveMarginOverrideCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Pricing.Common;
using FatturaFacile.Application.Pricing.Margin;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Pricing;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Pricing.MarginOverrides;

/// <summary>
/// Handles <see cref="ApproveMarginOverrideCommand"/> (Laravel "MarginApprovalController::approve"): the document must be
/// blocked by the guardrail and the user must be an owner, an administrator, hold the role the policy asks for or hold the
/// "pricing.approve" permission.
/// </summary>
/// <param name="documents">The document loader.</param>
/// <param name="guardrail">The margin guardrail.</param>
/// <param name="approvals">The approvals.</param>
/// <param name="memberships">The tenant memberships.</param>
/// <param name="user">The current user.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ApproveMarginOverrideCommandHandler(
    MarginDocumentLoader documents,
    MarginGuardrail guardrail,
    IRepository<MarginOverrideApproval> approvals,
    IRepository<TenantMembership> memberships,
    ICurrentUserService user,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<ApproveMarginOverrideCommand, MarginOverrideApprovalDto>
{
    /// <summary>The permission that lets a member authorize a below-margin document.</summary>
    public const string ApprovePermission = "pricing.approve";

    /// <inheritdoc/>
    public Task<MarginOverrideApprovalDto> Handle(ApproveMarginOverrideCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static bool Allows(TenantMembership membership, string? requiredRole)
    {
        var role = membership.Role;
        var privileged = string.Equals(role, TenantRoles.Owner, StringComparison.Ordinal) || string.Equals(role, TenantRoles.Admin, StringComparison.Ordinal);
        var named = requiredRole is not null && string.Equals(role, requiredRole, StringComparison.Ordinal);
        var granted = membership.Permissions.Contains(TenantRoles.Wildcard, StringComparer.Ordinal) || membership.Permissions.Contains(ApprovePermission, StringComparer.Ordinal);
        return privileged || named || granted;
    }

    private async Task<MarginOverrideApprovalDto> HandleCoreAsync(ApproveMarginOverrideCommand command, CancellationToken cancellationToken)
    {
        var documentType = command.DocumentType.Value!;
        var documentId = command.DocumentId.Value!.Value;
        var document = await documents.LoadAsync(documentType, documentId, cancellationToken).ConfigureAwait(false) ?? throw PricingErrors.MarginDocument();
        var evaluations = await guardrail.EvaluateDocumentAsync(document, cancellationToken).ConfigureAwait(false);
        var summary = MarginGuardrail.Summarize([.. evaluations]);
        var requiredRole = evaluations.FirstOrDefault(e => string.Equals(e.Status, MarginStatuses.Blocked, StringComparison.Ordinal))?.RequiresApprovalRole;

        var userId = user.UserId;
        var tenantId = tenants.TenantId;
        var found = userId is { } uid && tenantId is { } tid
            ? await memberships.ListAsync(m => m.UserId == uid && m.TenantId == tid && m.SuspendedAt == null, cancellationToken).ConfigureAwait(false)
            : [];
        if (userId is null || found.Count == 0 || !Allows(found[0], requiredRole))
        {
            throw new ForbiddenAccessException("Your role may not authorize a margin override.");
        }

        if (!string.Equals(summary.Status, MarginStatuses.Blocked, StringComparison.Ordinal))
        {
            throw PricingErrors.OverrideNotRequired();
        }

        var approval = new MarginOverrideApproval(documentType, documentId, summary.MarginPercent ?? 0m, summary.ThresholdPercent ?? 0m, userId.Value, clock.UtcNow);
        approval.AssignTenant(tenantId);
        approval.SetNotes(command.Notes.Value);
        await approvals.AddAsync(approval, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MarginOverridePresenter.Present(approval);
    }
}
