// <copyright file="PrefillF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Proposes the lines of the F24 paid in a month.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
public sealed record PrefillF24Query(string? Year, string? Month) : IQuery<F24PrefillDto>;
