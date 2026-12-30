// <copyright file="OutboxErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;

namespace FatturaFacile.Application.Outbox;

/// <summary>The refusals of the event platform.</summary>
public static class OutboxErrors
{
    /// <summary>The translation key of an invalid event.</summary>
    public const string InvalidEventKey = "event.invalid";

    /// <summary>The translation key of a breaking change of a published schema.</summary>
    public const string SchemaBreakingKey = "event.schema.breaking";

    /// <summary>The translation key of an unknown schema.</summary>
    public const string SchemaNotFoundKey = "event.schema.notFound";

    /// <summary>The translation key of a replay that selects no dead letter.</summary>
    public const string DeadLetterNotFoundKey = "outbox.deadLetterNotFound";

    /// <summary>An event that breaks an invariant or its payload contract.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="members">The invalid members.</param>
    /// <returns>The exception.</returns>
    public static OutboxProblemException InvalidEvent(string eventType, IReadOnlyList<string> members)
    {
        ArgumentNullException.ThrowIfNull(members);
        var fields = string.Join(", ", members);
        return new OutboxProblemException(422, InvalidEventKey, $"The event '{eventType}' is invalid: {fields}.", Parameters(("event", eventType), ("fields", fields)));
    }

    /// <summary>A change of a published schema that needs a new version.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="version">The version.</param>
    /// <param name="changes">The breaking changes.</param>
    /// <returns>The exception.</returns>
    public static OutboxProblemException SchemaBreaking(string eventType, int version, IReadOnlyList<string> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        return new OutboxProblemException(
            409,
            SchemaBreakingKey,
            string.Create(CultureInfo.InvariantCulture, $"Version {version} of '{eventType}' is published and cannot change: {string.Join("; ", changes)}. Publish a new version."),
            Parameters(("event", eventType), ("version", version)));
    }

    /// <summary>A schema that is not in the catalog.</summary>
    /// <param name="eventType">The event type.</param>
    /// <param name="version">The version.</param>
    /// <returns>The exception.</returns>
    public static OutboxProblemException SchemaNotFound(string eventType, int version) =>
        new(404, SchemaNotFoundKey, string.Create(CultureInfo.InvariantCulture, $"Version {version} of '{eventType}' is not in the event catalog."), Parameters(("event", eventType), ("version", version)));

    /// <summary>A replay that names messages that are not dead letters of the tenant.</summary>
    /// <returns>The exception.</returns>
    public static OutboxProblemException DeadLetterNotFound() =>
        new(404, DeadLetterNotFoundKey, "None of the selected messages is in the dead-letter queue.");

    private static Dictionary<string, object?> Parameters(params (string Name, object? Value)[] values) =>
        values.ToDictionary(v => v.Name, v => v.Value, StringComparer.Ordinal);
}
