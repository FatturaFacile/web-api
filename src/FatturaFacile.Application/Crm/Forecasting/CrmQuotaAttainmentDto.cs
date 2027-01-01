// <copyright file="CrmQuotaAttainmentDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Forecasting;

/// <summary>How much of a quota is won.</summary>
/// <param name="Target">The target.</param>
/// <param name="Achieved">The won amount.</param>
/// <param name="Remaining">The amount still missing.</param>
/// <param name="AttainmentPercent">Won over target.</param>
/// <param name="WonCount">The won deals.</param>
public sealed record CrmQuotaAttainmentDto(string Target, string Achieved, string Remaining, string AttainmentPercent, int WonCount);
