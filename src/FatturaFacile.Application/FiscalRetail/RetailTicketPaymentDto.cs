// <copyright file="RetailTicketPaymentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A payment of a ticket.</summary>
/// <param name="Method">The method.</param>
/// <param name="Amount">The amount kept, without the change.</param>
/// <param name="Reference">The card code or payment reference.</param>
public sealed record RetailTicketPaymentDto(string Method, decimal Amount, string? Reference);
