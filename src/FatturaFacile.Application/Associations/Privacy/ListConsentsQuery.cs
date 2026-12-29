// <copyright file="ListConsentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>Lists the consents, the latest first.</summary>
/// <param name="Grid">The paging and sorting.</param>
/// <param name="MemberId">Only this person.</param>
/// <param name="ActivityId">Only this activity.</param>
public sealed record ListConsentsQuery(GridRequest Grid, Guid? MemberId, Guid? ActivityId) : IRequest<GridResult<ConsentDto>>;
