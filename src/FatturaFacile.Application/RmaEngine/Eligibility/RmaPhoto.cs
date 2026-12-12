// <copyright file="RmaPhoto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Eligibility;

/// <summary>
/// A photo attached to a return line, taken by the customer or by the warehouse.
/// </summary>
/// <param name="Path">The stored path of the photo.</param>
/// <param name="Name">The name of the photo.</param>
/// <param name="Kind">Who took it: "customer" or "warehouse".</param>
public sealed record RmaPhoto(string Path, string? Name, string? Kind);
