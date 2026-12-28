// <copyright file="ListWorkflowSubjectTypesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Lists the subject types.</summary>
/// <param name="subjects">The documents.</param>
public sealed class ListWorkflowSubjectTypesQueryHandler(IWorkflowSubjectDirectory subjects)
    : IRequestHandler<ListWorkflowSubjectTypesQuery, IReadOnlyList<WorkflowSubjectTypeDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<WorkflowSubjectTypeDto>> Handle(ListWorkflowSubjectTypesQuery request, CancellationToken cancellationToken) =>
        Task.FromResult<IReadOnlyList<WorkflowSubjectTypeDto>>(
            [.. WorkflowSubjects.Modules.Select(s => new WorkflowSubjectTypeDto(s.Key, s.Value[0], subjects.Handles(s.Key)))]);
}
