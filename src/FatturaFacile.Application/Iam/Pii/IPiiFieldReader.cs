// <copyright file="IPiiFieldReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Pii;

/// <summary>
/// Reads the clear value of a masked or encrypted personal data field (the Laravel "field_encryption.models" catalog).
/// The default implementation exposes no entity type: register one when a module starts masking fields.
/// </summary>
public interface IPiiFieldReader
{
    /// <summary>
    /// Gets the entity types whose fields can be unmasked.
    /// </summary>
    public IReadOnlyCollection<string> EntityTypes { get; }

    /// <summary>
    /// Reads one field of one record of the active tenant.
    /// </summary>
    /// <param name="entityType">One of <see cref="EntityTypes"/>.</param>
    /// <param name="entityId">The record identifier.</param>
    /// <param name="field">The field name.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The clear value, or <see langword="null"/> when the record or the field does not exist.</returns>
    public Task<string?> ReadAsync(string entityType, string entityId, string field, CancellationToken cancellationToken);
}
