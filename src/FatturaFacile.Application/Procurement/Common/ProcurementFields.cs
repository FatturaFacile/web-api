// <copyright file="ProcurementFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// Reads the state of the optional fields of a request in the shape the validators need.
/// </summary>
public static class ProcurementFields
{
    /// <summary>
    /// Determines whether the request sent the field as an explicit null (a present field without a value).
    /// </summary>
    /// <typeparam name="T">The field type.</typeparam>
    /// <param name="field">The optional field.</param>
    /// <returns><see langword="true"/> when the field is present and null.</returns>
    public static bool IsExplicitNull<T>(Optional<T> field) => field.HasValue && field.Value is null;
}
