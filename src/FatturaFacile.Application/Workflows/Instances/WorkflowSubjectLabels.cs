// <copyright file="WorkflowSubjectLabels.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Workflows.Instances;

/// <summary>Resolves the labels of the documents of a page of results.</summary>
/// <param name="subjects">The documents.</param>
public sealed class WorkflowSubjectLabels(IWorkflowSubjectDirectory subjects)
{
    /// <summary>The label of every document that still exists.</summary>
    /// <param name="documents">The documents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The result.</returns>
    public async Task<IReadOnlyDictionary<Guid, string>> ReadAsync(IEnumerable<(string Type, Guid Id)> documents, CancellationToken cancellationToken)
    {
        var labels = new Dictionary<Guid, string>();
        foreach (var group in documents.Distinct().GroupBy(d => d.Type, StringComparer.Ordinal))
        {
            var found = await subjects.LookupAsync(group.Key, [.. group.Select(d => d.Id)], cancellationToken).ConfigureAwait(false);
            foreach (var (id, facts) in found)
            {
                labels[id] = facts.Label;
            }
        }

        return labels;
    }
}
