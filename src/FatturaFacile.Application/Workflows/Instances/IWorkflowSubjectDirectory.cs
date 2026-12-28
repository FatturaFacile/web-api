// <copyright file="IWorkflowSubjectDirectory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Looks up the documents that can be put under approval, within the current tenant and company.</summary>
public interface IWorkflowSubjectDirectory
{
    /// <summary>Tells whether documents of a subject type can be looked up.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <returns>The result.</returns>
    public bool Handles(string subjectType);

    /// <summary>The facts of the documents that exist among the ids.</summary>
    /// <param name="subjectType">The subject type.</param>
    /// <param name="ids">The ids.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public Task<IReadOnlyDictionary<Guid, WorkflowSubjectFacts>> LookupAsync(
        string subjectType,
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken);
}
