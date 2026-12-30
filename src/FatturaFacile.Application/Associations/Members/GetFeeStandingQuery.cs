// <copyright file="GetFeeStandingQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Members;

/// <summary>Shows the fee state of a person, overall or for a course.</summary>
/// <param name="MemberId">The person.</param>
/// <param name="CourseId">The course.</param>
public sealed record GetFeeStandingQuery(Guid MemberId, Guid? CourseId)
    : IRequest<FeeStandingDto>;
