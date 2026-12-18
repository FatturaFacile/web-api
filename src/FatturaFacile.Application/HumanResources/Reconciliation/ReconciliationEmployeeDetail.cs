// <copyright file="ReconciliationEmployeeDetail.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>What the Swiss salary declaration needs of an employee beyond the snapshot.</summary>
/// <param name="FirstName">The first name.</param>
/// <param name="LastName">The last name.</param>
/// <param name="HireDate">The day the employment started, as yyyy-MM-dd.</param>
/// <param name="TerminationDate">The day the employment ended, as yyyy-MM-dd.</param>
/// <param name="WeeklyHours">The contractual weekly hours of the time profile.</param>
public sealed record ReconciliationEmployeeDetail(string FirstName, string LastName, string HireDate, string? TerminationDate, decimal? WeeklyHours);
