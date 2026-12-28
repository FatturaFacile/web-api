// <copyright file="AddFormDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.EnrolmentForms;

/// <summary>Adds a required, optional or download-only document to a form.</summary>
/// <param name="FormId">The form.</param>
/// <param name="Title">The title.</param>
/// <param name="Mode">required, optional or download_only.</param>
/// <param name="SortOrder">The position.</param>
/// <param name="FileName">The name of the attached file.</param>
/// <param name="Content">The attached file.</param>
public sealed record AddFormDocumentCommand(
    Guid FormId,
    string? Title,
    string? Mode,
    int? SortOrder,
    string? FileName,
    ReadOnlyMemory<byte>? Content) : IRequest<EnrolmentFormDocumentDto>;
