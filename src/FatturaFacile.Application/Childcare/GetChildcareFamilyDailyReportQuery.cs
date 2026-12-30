// <copyright file="GetChildcareFamilyDailyReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the daily report of a child of the guardian.</summary>
/// <param name="Token">The personal token of the guardian.</param>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day, yyyy-MM-dd.</param>
public sealed record GetChildcareFamilyDailyReportQuery(string? Token, Guid ChildId, string? Date) : IRequest<ChildcareDailyReportDto>;
