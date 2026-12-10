// <copyright file="UpdateTenantPlanCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="UpdateTenantPlanCommand"/>: applies the fields sent, audits the before and after values and
/// describes the resulting plan.
/// </summary>
/// <param name="tenants">The tenant repository.</param>
/// <param name="describer">The plan describer.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateTenantPlanCommandHandler(
    IRepository<Tenant> tenants,
    TenantPlanDescriber describer,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateTenantPlanCommand, TenantPlanDto>
{
    /// <inheritdoc/>
    public Task<TenantPlanDto> Handle(UpdateTenantPlanCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<string, object?> Snapshot(Tenant tenant) => new(StringComparer.Ordinal)
    {
        ["plan_code"] = tenant.PlanCode,
        ["max_users"] = tenant.MaxUsers,
        ["max_custom_roles"] = tenant.MaxCustomRoles,
    };

    private async Task<TenantPlanDto> HandleCoreAsync(UpdateTenantPlanCommand command, CancellationToken cancellationToken)
    {
        var tenant = await tenants.GetByIdAsync(command.TenantId, cancellationToken).ConfigureAwait(false)
            ?? throw new EntityNotFoundException(AdminErrors.TenantNotFound, "The company does not exist.", parameters: null);
        var before = Snapshot(tenant);
        if (command.PlanCode.HasValue)
        {
            tenant.ChangePlan(command.PlanCode.Value!);
        }

        tenant.ChangeLimits(
            command.MaxUsers.HasValue ? command.MaxUsers.Value : tenant.MaxUsers,
            command.MaxCustomRoles.HasValue ? command.MaxCustomRoles.Value : tenant.MaxCustomRoles);

        tenants.Update(tenant);
        var change = JsonSerializer.Serialize(new { before, after = Snapshot(tenant) });
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.AccessPlanChanged, TenantId = tenant.Id, Reason = change }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await describer.DescribeAsync(tenant, cancellationToken).ConfigureAwait(false);
    }
}
