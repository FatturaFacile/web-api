// <copyright file="GetPermitAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the Swiss permits that have expired or end inside the warning window.</summary>
/// <param name="AsOf">The day of the audit, today when none.</param>
/// <param name="WarningDays">The warning window in days, 90 when none.</param>
public sealed record GetPermitAlertsQuery(DateOnly? AsOf, int? WarningDays) : IQuery<PermitAlertsDto>;
