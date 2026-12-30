// <copyright file="SignChildcareFamilyDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Signs a document of a child of the guardian with the typed name.</summary>
/// <param name="SignedName">The name typed by the guardian.</param>
/// <param name="Accept">The acceptance, which must be true.</param>
public sealed record SignChildcareFamilyDocumentCommand(string? SignedName, bool? Accept) : IRequest<ChildcareFamilySignedDocumentDto>
{
    /// <summary>Gets the personal token, taken from the header.</summary>
    [JsonIgnore]
    public string? Token { get; init; }

    /// <summary>Gets the document, taken from the route.</summary>
    [JsonIgnore]
    public Guid DocumentId { get; init; }
}
