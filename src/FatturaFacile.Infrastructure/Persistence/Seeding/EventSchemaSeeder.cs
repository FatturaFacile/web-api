// <copyright file="EventSchemaSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using FatturaFacile.Application.Outbox;
using FatturaFacile.Application.Outbox.Catalog;
using FatturaFacile.Domain.Outbox;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Persistence.Seeding;

/// <summary>
/// Registers the versions of the event catalog. Idempotent: identifiers derive from the type and the version, and a
/// published version may only gain or lose annotations.
/// </summary>
/// <param name="context">The database context.</param>
/// <param name="time">The clock.</param>
public sealed class EventSchemaSeeder(ApplicationDbContext context, TimeProvider time) : IDataSeeder
{
    private static readonly long IdentifierEpoch = new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero).ToUnixTimeMilliseconds();

    /// <inheritdoc/>
    public int Order => 89;

    /// <summary>Derives the identifier of a catalog entry: a UUIDv7 layout filled from a hash of its identity.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="version">The version.</param>
    /// <returns>The same identifier on every database.</returns>
    public static Guid DeterministicId(string eventType, int version)
    {
        var hash = SHA256.HashData(Encoding.UTF8.GetBytes(string.Create(CultureInfo.InvariantCulture, $"{eventType}|{version}")));
        Span<byte> bytes = stackalloc byte[16];
        hash.AsSpan(0, 16).CopyTo(bytes);
        for (var i = 0; i < 6; i++)
        {
            bytes[i] = (byte)(IdentifierEpoch >> (8 * (5 - i)));
        }

        bytes[6] = (byte)(0x70 | (bytes[6] & 0x0F));
        bytes[8] = (byte)(0x80 | (bytes[8] & 0x3F));
        return new Guid(bytes, bigEndian: true);
    }

    /// <inheritdoc/>
    public Task SeedAsync(CancellationToken cancellationToken) => SeedAsync(EventSchemaDocument.ReadEmbedded(), cancellationToken);

    /// <summary>Registers the given versions.</summary>
    /// <param name="documents">The schemas.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the catalog is up to date.</returns>
    /// <exception cref="OutboxProblemException">A published version changed beyond its annotations.</exception>
    public Task SeedAsync(IReadOnlyList<EventSchemaDocument> documents, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        return SeedCoreAsync(documents, cancellationToken);
    }

    private async Task SeedCoreAsync(IReadOnlyList<EventSchemaDocument> documents, CancellationToken cancellationToken)
    {
        var rows = await context.Set<EventSchema>().ToListAsync(cancellationToken).ConfigureAwait(false);
        var known = rows.ToDictionary(r => (r.EventType, r.Version));
        foreach (var document in documents)
        {
            if (!known.TryGetValue((document.EventType, document.Version), out var row))
            {
                _ = context.Set<EventSchema>().Add(new EventSchema
                {
                    Id = DeterministicId(document.EventType, document.Version),
                    EventType = document.EventType,
                    Version = document.Version,
                    SchemaJson = document.Json,
                    CreatedAt = time.GetUtcNow().UtcDateTime,
                });
                continue;
            }

            var changes = EventSchemaCompatibility.FindBreakingChanges(row.SchemaJson, document.Json);
            if (changes.Count > 0)
            {
                throw OutboxErrors.SchemaBreaking(document.EventType, document.Version, changes);
            }

            // Line endings differ between checkouts and are not a change.
            if (!string.Equals(row.SchemaJson.ReplaceLineEndings("\n"), document.Json.ReplaceLineEndings("\n"), StringComparison.Ordinal))
            {
                row.SchemaJson = document.Json;
            }
        }

        _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
