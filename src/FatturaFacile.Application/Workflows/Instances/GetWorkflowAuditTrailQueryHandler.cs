// <copyright file="GetWorkflowAuditTrailQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;
using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Reads the audit chain.</summary>
/// <param name="visibility">The visibility rules.</param>
/// <param name="entries">The entries.</param>
/// <param name="people">The member names.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetWorkflowAuditTrailQueryHandler(
    WorkflowVisibility visibility,
    IRepository<WorkflowAuditEntry> entries,
    IWorkflowPeopleDirectory people,
    IMapper mapper)
    : IRequestHandler<GetWorkflowAuditTrailQuery, IReadOnlyList<WorkflowAuditEntryDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkflowAuditEntryDto>> Handle(GetWorkflowAuditTrailQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<WorkflowAuditEntryDto>> HandleCoreAsync(GetWorkflowAuditTrailQuery request, CancellationToken cancellationToken)
    {
        var instance = await visibility.RequireAuditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = instance.Id;
        var chain = await entries.ListAsync(e => e.WorkflowInstanceId == id, cancellationToken).ConfigureAwait(false);
        var names = await people.NamesAsync([.. chain.Where(e => e.ActorUserId != null).Select(e => e.ActorUserId!.Value).Distinct()], cancellationToken)
            .ConfigureAwait(false);
        return
        [
            .. chain.OrderBy(e => e.Sequence).Select(e => mapper.Map<WorkflowAuditEntryDto>(e) with
            {
                ActorName = e.ActorUserId is { } actor ? names.GetValueOrDefault(actor) : null,
            }),
        ];
    }
}
