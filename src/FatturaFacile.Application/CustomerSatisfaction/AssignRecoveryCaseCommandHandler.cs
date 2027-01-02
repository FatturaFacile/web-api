// <copyright file="AssignRecoveryCaseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Assigns a case to members of the company.
/// </summary>
/// <param name="cases">The cases.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="views">The views.</param>
/// <param name="tenantProvider">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AssignRecoveryCaseCommandHandler(
    IRepository<DetractorRecoveryCase> cases,
    IRepository<TenantMembership> memberships,
    SurveyAnswerViews views,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AssignRecoveryCaseCommand, RecoveryCaseDto>
{
    /// <inheritdoc/>
    public Task<RecoveryCaseDto> Handle(AssignRecoveryCaseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task EnsureMemberAsync(Guid? userId, string field, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId.GetValueOrDefault();
        if (userId is { } id
            && !await memberships.AnyAsync(m => m.TenantId == tenantId && m.UserId == id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(field, $"The selected {field.Replace('_', ' ')} is invalid.");
        }
    }

    private async Task<RecoveryCaseDto> HandleCoreAsync(AssignRecoveryCaseCommand request, CancellationToken cancellationToken)
    {
        var row = await cases.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw SurveyErrors.CaseNotFound();
        await EnsureMemberAsync(request.AssignedAccountManagerId, "assigned_account_manager_id", cancellationToken).ConfigureAwait(false);
        await EnsureMemberAsync(request.AssignedSupportLeadId, "assigned_support_lead_id", cancellationToken).ConfigureAwait(false);
        row.AssignedAccountManagerId = request.AssignedAccountManagerId;
        row.AssignedSupportLeadId = request.AssignedSupportLeadId;
        cases.Update(row);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await views.CasesAsync([row], cancellationToken).ConfigureAwait(false))[0];
    }
}
