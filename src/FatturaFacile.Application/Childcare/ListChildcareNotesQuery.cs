// <copyright file="ListChildcareNotesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Lists the notes, newest first.</summary>
/// <param name="Grid">Paging, sorting and filters.</param>
/// <param name="ChildId">Only this child.</param>
/// <param name="Date">Only this day.</param>
public sealed record ListChildcareNotesQuery(GridRequest Grid, Guid? ChildId, DateOnly? Date) : IRequest<GridResult<ChildcareNoteDto>>;
