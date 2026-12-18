// <copyright file="PayrollTimeInputDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>A variable payroll input worked out from the working time.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="WageTypeCode">The wage type.</param>
/// <param name="Quantity">The hours.</param>
/// <param name="Rate">The rate of an hour.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Note">The note.</param>
public sealed record PayrollTimeInputDto(Guid Id, string WageTypeCode, decimal Quantity, decimal Rate, decimal Amount, string? Note);
