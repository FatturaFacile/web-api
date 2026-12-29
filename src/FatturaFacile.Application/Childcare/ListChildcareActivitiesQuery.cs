// <copyright file="ListChildcareActivitiesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the activities with their enrolments.</summary>
public sealed record ListChildcareActivitiesQuery : IRequest<IReadOnlyList<ChildcareActivityDto>>;
