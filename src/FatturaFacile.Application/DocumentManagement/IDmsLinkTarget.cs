// <copyright file="IDmsLinkTarget.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>A type of record a document can be linked to.</summary>
public interface IDmsLinkTarget
{
    /// <summary>Gets the name of the type, as sent in linkable_type.</summary>
    public string Type { get; }

    /// <summary>Finds a record of the company.</summary>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What the record is called, or <see langword="null"/> when it does not exist.</returns>
    public Task<string?> FindLabelAsync(Guid id, CancellationToken cancellationToken);
}
