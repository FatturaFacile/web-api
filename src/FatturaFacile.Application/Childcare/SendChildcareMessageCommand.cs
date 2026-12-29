// <copyright file="SendChildcareMessageCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Sends a message to the family of a child.</summary>
/// <param name="Body">The text.</param>
public sealed record SendChildcareMessageCommand(string? Body) : IRequest<ChildcareMessageDto>
{
    /// <summary>Gets the child, taken from the route.</summary>
    [JsonIgnore]
    public Guid ChildId { get; init; }
}
