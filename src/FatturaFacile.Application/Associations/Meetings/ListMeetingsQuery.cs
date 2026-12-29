// <copyright file="ListMeetingsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Lists the meetings.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="Body">Only this body.</param>
/// <param name="Status">Only this status.</param>
public sealed record ListMeetingsQuery(GridRequest Grid, string? Body, string? Status) : IRequest<GridResult<MeetingDto>>;
