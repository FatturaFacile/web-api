// <copyright file="CustomFieldValueError.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A refused value of a record.</summary>
/// <param name="Field">The path of the request.</param>
/// <param name="Code">The key under VAL, or under ERR when <paramref name="IsRule"/> is false.</param>
/// <param name="IsRule">Whether the code is a generic validation rule.</param>
/// <param name="Name">The label of the field for a rule, the placeholder of the text otherwise.</param>
public sealed record CustomFieldValueError(string Field, string Code, bool IsRule, string? Name = null);
