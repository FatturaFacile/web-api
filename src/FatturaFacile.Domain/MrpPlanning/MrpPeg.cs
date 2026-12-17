// <copyright file="MrpPeg.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.MrpPlanning;

/// <summary>A demand covered by a proposal.</summary>
/// <param name="Type">The demand source type.</param>
/// <param name="Id">The demand source.</param>
/// <param name="Quantity">The covered quantity.</param>
public sealed record MrpPeg(string Type, string Id, decimal Quantity);
