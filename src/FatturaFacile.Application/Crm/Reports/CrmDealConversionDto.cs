// <copyright file="CrmDealConversionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>The closed deals.</summary>
/// <param name="Won">The won deals.</param>
/// <param name="Lost">The lost deals.</param>
/// <param name="WonAmount">The won amount.</param>
/// <param name="LostAmount">The lost amount.</param>
/// <param name="WinRate">The won share in percent.</param>
public sealed record CrmDealConversionDto(int Won, int Lost, string WonAmount, string LostAmount, decimal WinRate);
