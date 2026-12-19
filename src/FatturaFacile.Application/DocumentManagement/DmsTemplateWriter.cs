// <copyright file="DmsTemplateWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Checks the approvers of the steps of a template against the company and writes the steps.</summary>
/// <param name="steps">The steps of the templates.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="permissions">The module permission catalog.</param>
/// <param name="tenant">The tenant.</param>
public sealed class DmsTemplateWriter(
    IRepository<DmsApprovalTemplateStep> steps,
    IRepository<TenantMembership> memberships,
    IRepository<ModulePermission> permissions,
    ITenantProvider tenant)
{
    /// <summary>The module whose write roles may decide a step.</summary>
    public const string Module = "documents";

    /// <summary>Requires every named user to be an active member and every named role to have write access to the documents.</summary>
    /// <param name="inputs">The steps.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A step names somebody who cannot decide.</exception>
    public Task EnsureApproversAsync(IReadOnlyList<DmsApprovalStepInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return EnsureApproversCoreAsync(inputs, cancellationToken);
    }

    /// <summary>Adds the steps of a template, numbered from 1.</summary>
    /// <param name="templateId">The template.</param>
    /// <param name="inputs">The steps.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AddStepsAsync(Guid templateId, IReadOnlyList<DmsApprovalStepInput> inputs, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inputs);
        return AddStepsCoreAsync(templateId, inputs, cancellationToken);
    }

    /// <summary>Removes every step of a template.</summary>
    /// <param name="templateId">The template.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task RemoveStepsAsync(Guid templateId, CancellationToken cancellationToken)
    {
        foreach (var step in await steps.ListAsync(s => s.TemplateId == templateId, cancellationToken).ConfigureAwait(false))
        {
            steps.Remove(step);
        }
    }

    private async Task EnsureApproversCoreAsync(IReadOnlyList<DmsApprovalStepInput> inputs, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var members = (await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
            .Where(m => !m.IsSuspended)
            .Select(m => m.UserId)
            .ToHashSet();
        var roles = (await permissions.ListAsync(p => p.Module == Module && p.Access == ModuleAccessLevel.Write, cancellationToken).ConfigureAwait(false))
            .SelectMany(p => p.AllowedRoles)
            .Where(role => !string.Equals(role, TenantRoles.Wildcard, StringComparison.Ordinal))
            .ToHashSet(StringComparer.Ordinal);
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            if (string.Equals(input.ApproverType, DmsApproverTypes.User, StringComparison.Ordinal))
            {
                if (input.ApproverUserId is not { } userId || !members.Contains(userId))
                {
                    throw DmsErrors.ApproverNotMember(index);
                }
            }
            else if (input.ApproverRole is not { } role || !roles.Contains(role))
            {
                throw DmsErrors.RoleCannotDecide(index);
            }
        }
    }

    private async Task AddStepsCoreAsync(Guid templateId, IReadOnlyList<DmsApprovalStepInput> inputs, CancellationToken cancellationToken)
    {
        for (var index = 0; index < inputs.Count; index++)
        {
            var input = inputs[index];
            var isUser = string.Equals(input.ApproverType, DmsApproverTypes.User, StringComparison.Ordinal);
            await steps.AddAsync(
                new DmsApprovalTemplateStep
                {
                    TemplateId = templateId,
                    Position = index + 1,
                    Name = input.Name!.Trim(),
                    ApproverType = input.ApproverType!,
                    ApproverUserId = isUser ? input.ApproverUserId : null,
                    ApproverRole = isUser ? null : input.ApproverRole,
                },
                cancellationToken).ConfigureAwait(false);
        }
    }
}
