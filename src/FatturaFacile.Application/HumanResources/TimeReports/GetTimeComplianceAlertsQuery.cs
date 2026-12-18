// <copyright file="GetTimeComplianceAlertsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>Finds the violations of the legal working time rules of a user in a period.</summary>
/// <param name="EmployeeId">The user, or null for the current user.</param>
/// <param name="From">The first local day, inclusive.</param>
/// <param name="To">The last local day, inclusive.</param>
/// <param name="Jurisdiction">IT or CH, or null for the one of the time profile (CH without a profile).</param>
public sealed record GetTimeComplianceAlertsQuery(Guid? EmployeeId, DateOnly? From, DateOnly? To, string? Jurisdiction) : IRequest<IReadOnlyList<TimeComplianceAlertDto>>;
