// <copyright file="ListTrainingCoursesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Lists the training courses by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListTrainingCoursesQuery(GridRequest Grid) : IRequest<GridResult<TrainingCourseDto>>;
