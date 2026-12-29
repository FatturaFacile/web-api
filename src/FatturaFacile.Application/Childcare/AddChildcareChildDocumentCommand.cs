// <copyright file="AddChildcareChildDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Puts a document in the folder of a child: with a file it is returned, without one it is requested from the family.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Title">The title.</param>
/// <param name="RequirementId">The form it answers.</param>
/// <param name="Content">The file, when one is uploaded.</param>
public sealed record AddChildcareChildDocumentCommand(Guid ChildId, string? Title, Guid? RequirementId, ReadOnlyMemory<byte>? Content) : IRequest<ChildcareChildDocumentDto>;
