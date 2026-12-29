// <copyright file="CreateChildcareNoteCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Records a note about a child.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Date">The day.</param>
/// <param name="Category">The category.</param>
/// <param name="Body">The text.</param>
/// <param name="VisibleToFamily">Whether the family sees it.</param>
public sealed record CreateChildcareNoteCommand(Guid? ChildId, DateOnly? Date, string? Category, string? Body, bool? VisibleToFamily) : IRequest<ChildcareNoteDto>;
