// <copyright file="CarrierDriverField.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Carriers;

/// <summary>
/// A connection setting a carrier driver reads (never its value).
/// </summary>
/// <param name="Key">The key among the credentials of the carrier.</param>
/// <param name="Type">The kind of input: "text", "secret", "url" or "select".</param>
/// <param name="Required">Whether the driver needs the setting.</param>
/// <param name="Options">The accepted values of a "select" setting.</param>
public sealed record CarrierDriverField(string Key, string Type, bool Required, IReadOnlyList<string>? Options = null);
