// <copyright file="SendContactAreaLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AreaLinks;

/// <summary>Sends a contact the personal link to the member area.</summary>
/// <param name="ContactId">The contact.</param>
public sealed record SendContactAreaLinkCommand(Guid ContactId) : IRequest;
