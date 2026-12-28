// <copyright file="ReturnCommercialDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Records goods given back; without lines every open quantity is returned.</summary>
/// <param name="Lines">The quantities.</param>
public sealed record ReturnCommercialDocumentCommand(IReadOnlyList<CommercialDocumentReturnLineInput>? Lines) : IRequest<CommercialDocumentDto>
{
    /// <summary>Gets the sale document, taken from the route.</summary>
    public Guid Id { get; init; }
}
