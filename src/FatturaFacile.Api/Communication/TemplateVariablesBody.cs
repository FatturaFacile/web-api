// <copyright file="TemplateVariablesBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Api.Communication;

/// <summary>The variables of a preview.</summary>
public sealed class TemplateVariablesBody
{
    /// <summary>Gets the variables.</summary>
    public IReadOnlyDictionary<string, JsonElement>? Variables { get; init; }
}
