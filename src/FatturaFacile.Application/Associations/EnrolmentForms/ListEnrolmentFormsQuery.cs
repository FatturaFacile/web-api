// <copyright file="ListEnrolmentFormsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Lists the enrolment forms.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListEnrolmentFormsQuery(
    GridRequest Grid) : IRequest<GridResult<EnrolmentFormDto>>;
