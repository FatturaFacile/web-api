// <copyright file="VerifyWorkflowAuditTrailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Verifies the audit chain.</summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="entries">The entries.</param>
/// <param name="trail">The chain rules.</param>
public sealed class VerifyWorkflowAuditTrailQueryHandler(WorkflowVisibility visibility, IRepository<WorkflowAuditEntry> entries, WorkflowAuditTrail trail)
    : IRequestHandler<VerifyWorkflowAuditTrailQuery, WorkflowAuditVerificationDto>
{
    /// <inheritdoc/>
    public Task<WorkflowAuditVerificationDto> Handle(VerifyWorkflowAuditTrailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<WorkflowAuditVerificationDto> HandleCoreAsync(VerifyWorkflowAuditTrailQuery request, CancellationToken cancellationToken)
    {
        var instance = await visibility.RequireAuditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = instance.Id;
        var chain = await entries.ListAsync(e => e.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        return trail.Verify(instance, chain);
    }
}
