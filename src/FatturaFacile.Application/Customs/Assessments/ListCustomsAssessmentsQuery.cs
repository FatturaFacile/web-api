// <copyright file="ListCustomsAssessmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Searches the archive, newest document first.</summary>
/// <param name="Mrn">The start of the movement reference number.</param>
/// <param name="DocumentType">Only this document type.</param>
/// <param name="Direction">"import" or "export".</param>
/// <param name="DateFrom">The first document date.</param>
/// <param name="DateTo">The last document date.</param>
/// <param name="Grid">The grid request.</param>
public sealed record ListCustomsAssessmentsQuery(string? Mrn, string? DocumentType, string? Direction, DateOnly? DateFrom, DateOnly? DateTo, GridRequest Grid)
    : IRequest<GridResult<CustomsAssessmentDecisionDto>>;
