// <copyright file="GetCrmPipelineReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Reports;

/// <summary>Reports the open deals.</summary>
/// <param name="From">The first expected closing day.</param>
/// <param name="To">The last expected closing day.</param>
/// <param name="OwnerUserId">Only the deals of this owner.</param>
public sealed record GetCrmPipelineReportQuery(DateOnly? From, DateOnly? To, Guid? OwnerUserId) : IQuery<CrmPipelineReportDto>;
