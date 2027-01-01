// <copyright file="ViesAnswer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The answer of VIES.</summary>
/// <param name="Valid">Whether the number is registered.</param>
/// <param name="Name">The registered name.</param>
/// <param name="Address">The registered address.</param>
public sealed record ViesAnswer(bool Valid, string? Name, string? Address);
