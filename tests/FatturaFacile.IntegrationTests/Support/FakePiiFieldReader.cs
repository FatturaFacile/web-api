// <copyright file="FakePiiFieldReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Pii;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A personal data catalog with one entity type ("contact") whose "tax_id" field reads "secret-{id}".
/// </summary>
public sealed class FakePiiFieldReader : IPiiFieldReader
{
    public const string Prefix = "secret-";

    public IReadOnlyCollection<string> EntityTypes => ["contact"];

    public Task<string?> ReadAsync(string entityType, string entityId, string field, CancellationToken cancellationToken) =>
        Task.FromResult(string.Equals(field, "tax_id", StringComparison.Ordinal) ? Prefix + entityId : null);
}
