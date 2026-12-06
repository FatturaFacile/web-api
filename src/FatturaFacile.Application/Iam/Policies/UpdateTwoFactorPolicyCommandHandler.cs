// <copyright file="UpdateTwoFactorPolicyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.TwoFactor;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// Handles <see cref="UpdateTwoFactorPolicyCommand"/>: an administrator cannot require a second factor before enrolling
/// their own (422).
/// </summary>
/// <param name="policies">The policy repository.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="tenantProvider">The active tenant.</param>
/// <param name="twoFactor">The second factor gateway.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTwoFactorPolicyCommandHandler(
    IRepository<TenantSecurityPolicy> policies,
    ICurrentUserService currentUser,
    ITenantProvider tenantProvider,
    ITwoFactorGateway twoFactor,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTwoFactorPolicyCommand, TwoFactorPolicyDto>
{
    /// <inheritdoc/>
    public Task<TwoFactorPolicyDto> Handle(UpdateTwoFactorPolicyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.RequireTwoFactor == true, cancellationToken);
    }

    private async Task<TwoFactorPolicyDto> HandleCoreAsync(bool required, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new BadRequestException("missing_tenant_context", "A tenant context is required.");
        var userId = currentUser.UserId ?? throw new UnauthenticatedException();
        if (required && !(await twoFactor.GetStateAsync(userId, cancellationToken).ConfigureAwait(false)).Enabled)
        {
            throw RequestValidationException.ForField("require_two_factor", "Enable your own second factor before requiring it.");
        }

        var rows = await policies.ListAsync(p => p.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var entity = rows.Count > 0 ? rows[0] : new TenantSecurityPolicy();
        entity.Apply(entity.Values with { TwoFactorRoles = required ? [TwoFactorRequirement.EveryMember] : [] });
        if (rows.Count == 0)
        {
            entity.AssignTenant(tenantId);
            await policies.AddAsync(entity, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            policies.Update(entity);
        }

        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TwoFactorPolicyUpdated }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TwoFactorPolicyDto.From(entity.Values);
    }
}
