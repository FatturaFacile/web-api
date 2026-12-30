// <copyright file="BulkRuleSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The effective setting of one rule.</summary>
/// <param name="Enabled">Whether the rule runs.</param>
/// <param name="Severity">The severity.</param>
/// <param name="Config">The settings.</param>
public sealed record BulkRuleSetting(bool Enabled, string Severity, JsonElement? Config = null);
