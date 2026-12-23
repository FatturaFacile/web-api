// <copyright file="PagoPaBankCreditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PagoPa;

/// <summary>A credit of a bank statement a flow of the settlement can be matched with.</summary>
/// <param name="Id">The identifier of the line.</param>
/// <param name="BookingDate">The booking date.</param>
/// <param name="AmountCents">The amount with the bank charges, in cents.</param>
/// <param name="Description">The remittance information.</param>
/// <param name="Reference">The reference of the movement.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="MatchedFlowId">The flow the credit was matched with.</param>
public sealed record PagoPaBankCreditDto(
    Guid Id,
    DateOnly BookingDate,
    long AmountCents,
    string? Description,
    string? Reference,
    string? CounterpartName,
    Guid? MatchedFlowId);
