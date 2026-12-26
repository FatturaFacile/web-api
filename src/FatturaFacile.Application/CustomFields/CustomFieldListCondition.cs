// <copyright file="CustomFieldListCondition.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CustomFields;

/// <summary>One comparison of a list filter.</summary>
/// <param name="Key">The key of the field.</param>
/// <param name="Operator">One of <see cref="CustomFieldCatalogs.FilterOperators"/>.</param>
/// <param name="Value">The value compared.</param>
public sealed record CustomFieldListCondition(string Key, string Operator, string Value);
