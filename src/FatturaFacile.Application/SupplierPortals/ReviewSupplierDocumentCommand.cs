// <copyright file="ReviewSupplierDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Accepts or rejects a document.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Accept">Whether accepted.</param>
/// <param name="Reason">The rejection reason.</param>
/// <param name="Details">Corrections of the reviewer.</param>
public sealed record ReviewSupplierDocumentCommand(Guid Id, bool Accept, string? Reason, AcceptDocumentInput? Details = null) : IRequest<DocumentSubmissionDto>
{
    /// <summary>Gets notes only the buyer sees.</summary>
    public string? ReviewerNotes { get; init; }
}
