// <copyright file="GetFivePerMilleReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.FivePerMille;

/// <summary>Reports how an allocation was used, by category.</summary>
/// <param name="AllocationId">The allocation.</param>
public sealed record GetFivePerMilleReportQuery(Guid AllocationId) : IRequest<FivePerMilleReportDto>;
