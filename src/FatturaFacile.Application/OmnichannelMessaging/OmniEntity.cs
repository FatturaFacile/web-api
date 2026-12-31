// <copyright file="OmniEntity.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The ERP record a message is about, with the texts placeholders take from it.</summary>
/// <param name="Type">The record type.</param>
/// <param name="Id">The record.</param>
/// <param name="Label">The number, title or name of the record.</param>
public sealed record OmniEntity(string Type, Guid Id, string Label)
{
    /// <summary>Gets the customer.</summary>
    public Guid? ContactId { get; init; }

    /// <summary>Gets the name of the customer.</summary>
    public string? ContactName { get; init; }

    /// <summary>Gets the stored number of the customer.</summary>
    public string? Phone { get; init; }

    /// <summary>Gets the values by placeholder source, such as "entity.number".</summary>
    public IReadOnlyDictionary<string, string> Values { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Keeps the customer out of logs.</summary>
    /// <returns>The record type.</returns>
    public override string ToString() => Type;
}
