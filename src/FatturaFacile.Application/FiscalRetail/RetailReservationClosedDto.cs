// <copyright file="RetailReservationClosedDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The outcome of ending the holds of an order.</summary>
/// <param name="Reference">The order reference.</param>
/// <param name="Changed">The number of holds ended.</param>
public sealed record RetailReservationClosedDto(string Reference, int Changed);
