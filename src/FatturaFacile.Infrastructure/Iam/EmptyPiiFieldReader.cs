// <copyright file="EmptyPiiFieldReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Pii;

namespace FatturaFacile.Infrastructure.Iam;

/// <summary>
/// Default <see cref="IPiiFieldReader"/>: no module masks or encrypts personal data fields yet, so no entity type can
/// be unmasked (every request fails validation, as the Laravel "field_encryption.models" catalog does when empty).
/// </summary>
public sealed class EmptyPiiFieldReader : IPiiFieldReader
{
    /// <inheritdoc/>
    public IReadOnlyCollection<string> EntityTypes => [];

    /// <inheritdoc/>
    public Task<string?> ReadAsync(string entityType, string entityId, string field, CancellationToken cancellationToken) =>
        Task.FromResult<string?>(null);
}
