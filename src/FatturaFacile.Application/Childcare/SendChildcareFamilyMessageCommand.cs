// <copyright file="SendChildcareFamilyMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Sends a message of a family about one of its children.</summary>
/// <param name="ChildId">The child.</param>
/// <param name="Body">The text.</param>
public sealed record SendChildcareFamilyMessageCommand(Guid? ChildId, string? Body) : IRequest<ChildcareFamilyMessageReceiptDto>
{
    /// <summary>Gets the personal token, taken from the header.</summary>
    [JsonIgnore]
    public string? Token { get; init; }
}
