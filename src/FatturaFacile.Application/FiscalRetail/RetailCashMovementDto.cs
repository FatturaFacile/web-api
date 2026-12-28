// <copyright file="RetailCashMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A movement of the cash drawer.</summary>
/// <param name="Id">The record.</param>
/// <param name="PosSessionId">The session.</param>
/// <param name="Type">The retail kind.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reason">Why.</param>
/// <param name="UserId">Who.</param>
/// <param name="CreatedAt">When.</param>
public sealed record RetailCashMovementDto(Guid Id, Guid PosSessionId, string Type, decimal Amount, string? Reason, Guid? UserId, DateTime? CreatedAt);
