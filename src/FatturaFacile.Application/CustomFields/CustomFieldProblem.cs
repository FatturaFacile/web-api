// <copyright file="CustomFieldProblem.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>A broken rule of a definition or layout, translated as "CUSTOM_FIELDS.ERR.{code}".</summary>
/// <param name="Field">The field of the request.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The value of the "{name}" or "{key}" placeholder, if any.</param>
public sealed record CustomFieldProblem(string Field, string Code, string? Name = null);
