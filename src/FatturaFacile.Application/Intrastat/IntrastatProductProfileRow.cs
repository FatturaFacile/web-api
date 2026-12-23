// <copyright file="IntrastatProductProfileRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intrastat;

namespace FatturaFacile.Application.Intrastat;

/// <summary>A profile with the name of its product, as the grid reads it.</summary>
/// <param name="Profile">The profile.</param>
/// <param name="ProductName">The name of the product, when the product is still there.</param>
public sealed record IntrastatProductProfileRow(IntrastatProductProfile Profile, string? ProductName);
