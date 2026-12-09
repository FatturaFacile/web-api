// <copyright file="AuditPeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AiCognitive.Audit;

/// <summary>
/// The period of the usage and audit view, both days included.
/// </summary>
/// <param name="From">The first day, "yyyy-MM-dd".</param>
/// <param name="To">The last day, "yyyy-MM-dd".</param>
public sealed record AuditPeriodDto(string From, string To);
