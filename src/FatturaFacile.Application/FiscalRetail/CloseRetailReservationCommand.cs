// <copyright file="CloseRetailReservationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Ends the active holds of an order.</summary>
/// <param name="Reference">The order reference.</param>
/// <param name="Status">Committed when the order became a sale, released when it was dropped.</param>
public sealed record CloseRetailReservationCommand(string Reference, string Status) : IRequest<RetailReservationClosedDto>;
