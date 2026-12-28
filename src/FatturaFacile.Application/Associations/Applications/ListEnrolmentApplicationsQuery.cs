// <copyright file="ListEnrolmentApplicationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Applications;

/// <summary>Lists enrolment applications (grid protocol).</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Status">The status filter.</param>
/// <param name="FormId">The form filter.</param>
public sealed record ListEnrolmentApplicationsQuery(
    GridRequest Grid,
    string? Status,
    Guid? FormId) : IRequest<GridResult<EnrolmentApplicationDto>>;
