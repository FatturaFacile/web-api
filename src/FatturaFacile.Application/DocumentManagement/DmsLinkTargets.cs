// <copyright file="DmsLinkTargets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>The records a document can be linked to.</summary>
/// <param name="targets">The registered types.</param>
public sealed class DmsLinkTargets(IEnumerable<IDmsLinkTarget> targets)
{
    private readonly Dictionary<string, IDmsLinkTarget> _byType = targets.ToDictionary(t => t.Type, StringComparer.Ordinal);

    /// <summary>Gets the names of the types that can be linked.</summary>
    public IReadOnlyCollection<string> Types => _byType.Keys;

    /// <summary>Tells whether a type can be linked.</summary>
    /// <param name="type">The type.</param>
    /// <returns>True when the type is registered.</returns>
    public bool Supports(string? type) => type is not null && _byType.ContainsKey(type);

    /// <summary>Finds what a record is called.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label, or <see langword="null"/> when the type is unknown or the record does not exist.</returns>
    public Task<string?> FindLabelAsync(string type, Guid id, CancellationToken cancellationToken) =>
        _byType.TryGetValue(type, out var target) ? target.FindLabelAsync(id, cancellationToken) : Task.FromResult<string?>(null);

    /// <summary>Checks a type and a record, for the routes that link a document.</summary>
    /// <param name="type">The type.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The label of the record.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The type is unknown or the record does not exist.</exception>
    public async Task<string> RequireAsync(string type, Guid id, CancellationToken cancellationToken)
    {
        var label = Supports(type) ? await FindLabelAsync(type, id, cancellationToken).ConfigureAwait(false) : throw DmsDocumentErrors.LinkTypeInvalid();
        return label ?? throw DmsDocumentErrors.LinkTargetNotFound();
    }
}
