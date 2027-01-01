// <copyright file="ListQualificationAssessmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Lists assessments, newest first.</summary>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">The status.</param>
/// <param name="Page">The page.</param>
/// <param name="PerPage">The page size.</param>
public sealed record ListQualificationAssessmentsQuery(Guid? SupplierId, string? Status, int? Page, int? PerPage) : IRequest<GridPagedResult<QualificationAssessmentDto>>;
