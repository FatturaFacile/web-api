// <copyright file="MesKeyOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingMes;

/// <summary>A signing key and the companies it may address.</summary>
public sealed class MesKeyOptions
{
    /// <summary>Gets or sets the shared secret.</summary>
    public string Secret { get; set; } = string.Empty;

    /// <summary>Gets the companies the key may address.</summary>
    public IList<Guid> Tenants { get; } = [];
}
