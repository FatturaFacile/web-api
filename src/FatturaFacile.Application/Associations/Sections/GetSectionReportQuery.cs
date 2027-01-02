// <copyright file="GetSectionReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Sections;

/// <summary>The separate accounts of the sections for a year.</summary>
/// <param name="Year">The year.</param>
public sealed record GetSectionReportQuery(int Year) : IRequest<SectionReportDto>;
