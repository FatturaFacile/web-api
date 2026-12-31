// <copyright file="ChildcareNoteDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Childcare;

/// <summary>A note about a child.</summary>
/// <param name="Id">The note.</param>
/// <param name="ChildId">The child.</param>
/// <param name="ChildName">The name of the child.</param>
/// <param name="Date">The day.</param>
/// <param name="Category">The category.</param>
/// <param name="Body">The text.</param>
/// <param name="VisibleToFamily">Whether the family sees it.</param>
/// <param name="AuthorId">The author.</param>
/// <param name="CreatedAt">When it was created.</param>
/// <param name="UpdatedAt">When it was changed.</param>
public sealed record ChildcareNoteDto(Guid Id, Guid ChildId, string? ChildName, DateOnly Date, string Category, string Body, bool VisibleToFamily, Guid? AuthorId, DateTime? CreatedAt, DateTime? UpdatedAt);
