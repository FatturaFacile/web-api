// <copyright file="GetCustomsStatisticsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Gets the totals by month, direction and document type.</summary>
/// <param name="DateFrom">The first document date.</param>
/// <param name="DateTo">The last document date.</param>
public sealed record GetCustomsStatisticsQuery(DateOnly? DateFrom, DateOnly? DateTo) : IRequest<IReadOnlyList<CustomsStatisticsRowDto>>;
