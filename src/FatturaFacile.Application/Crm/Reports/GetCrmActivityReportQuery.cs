// <copyright file="GetCrmActivityReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Reports the activities due in a period.</summary>
/// <param name="From">The first due day.</param>
/// <param name="To">The last due day.</param>
/// <param name="AssignedUserId">Only the activities of this person.</param>
public sealed record GetCrmActivityReportQuery(DateOnly? From, DateOnly? To, Guid? AssignedUserId) : IQuery<CrmActivityReportDto>;
