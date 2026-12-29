// <copyright file="GetChildcareDailyReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Returns the day of a child as the family sees it.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day, yyyy-MM-dd; today when empty.</param>
public sealed record GetChildcareDailyReportQuery(Guid ChildId, string? Date) : IRequest<ChildcareDailyReportDto>;
