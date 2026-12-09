// <copyright file="ListWorkshopsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.AdventureParks.Workshops;

/// <summary>
/// Lists the workshops of the company.
/// </summary>
public sealed record ListWorkshopsQuery : IRequest<IReadOnlyList<WorkshopDto>>;
