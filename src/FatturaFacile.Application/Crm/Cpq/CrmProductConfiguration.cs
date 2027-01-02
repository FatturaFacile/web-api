// <copyright file="CrmProductConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>A product configuration that can be quoted.</summary>
/// <param name="Quantity">The configured quantity.</param>
/// <param name="TotalNet">The net total of that quantity.</param>
/// <param name="Currency">The currency.</param>
public sealed record CrmProductConfiguration(decimal Quantity, decimal TotalNet, string Currency);
