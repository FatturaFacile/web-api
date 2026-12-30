// <copyright file="ICollaborationRecordSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Collaboration;

/// <summary>
/// A kind of record that collaboration features attach to. A module makes its records searchable and commentable by
/// registering an implementation; a type that is not registered is refused, so a client can never point a comment at an
/// arbitrary table. Every read stays inside the given company.
/// </summary>
public interface ICollaborationRecordSource
{
    /// <summary>Gets the stable key used in URLs and in the comments (at most 40 characters).</summary>
    public string Key { get; }

    /// <summary>Gets the module whose read access opens this type.</summary>
    public string Module { get; }

    /// <summary>Gets the English name of the type, used when no translation exists.</summary>
    public string Label { get; }

    /// <summary>Gets the names the record type is stored under in the audit ledger.</summary>
    public IReadOnlyList<string> LedgerTypes { get; }

    /// <summary>Finds a record of the company.</summary>
    /// <param name="id">The record.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record, or null when the company has no such one.</returns>
    public Task<CollaborationRecord?> FindAsync(Guid id, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>Finds several records of the company.</summary>
    /// <param name="ids">The records.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records the company has, in no particular order.</returns>
    public Task<IReadOnlyList<CollaborationRecord>> FindManyAsync(IReadOnlyCollection<Guid> ids, Guid tenantId, CancellationToken cancellationToken);

    /// <summary>Finds the records of the company that contain a text.</summary>
    /// <param name="term">The text, already lower case.</param>
    /// <param name="tenantId">The company.</param>
    /// <param name="limit">The most records to return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matching records.</returns>
    public Task<IReadOnlyList<CollaborationRecord>> SearchAsync(string term, Guid tenantId, int limit, CancellationToken cancellationToken);
}
