// <copyright file="LeaveAccrualsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Leave;

/// <summary>The outcome of an accrual run.</summary>
/// <param name="BalancesAccrued">The number of balances accrued.</param>
public sealed record LeaveAccrualsDto(int BalancesAccrued);
