// <copyright file="GetCustomsAssessmentFileQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs.Assessments;

/// <summary>Downloads a file of a decision.</summary>
/// <param name="Id">The decision.</param>
/// <param name="Kind">The file.</param>
public sealed record GetCustomsAssessmentFileQuery(Guid Id, CustomsAssessmentFileKind Kind) : IRequest<CustomsFile>;
