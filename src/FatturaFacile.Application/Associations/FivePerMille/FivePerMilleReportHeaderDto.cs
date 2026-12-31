// <copyright file="FivePerMilleReportHeaderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>The allocation of a report.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="ReferenceYear">The reference year.</param>
/// <param name="ReceivedOn">The day it was received.</param>
/// <param name="Amount">The amount.</param>
public sealed record FivePerMilleReportHeaderDto(Guid Id, string ReferenceYear, DateOnly ReceivedOn, decimal Amount);
