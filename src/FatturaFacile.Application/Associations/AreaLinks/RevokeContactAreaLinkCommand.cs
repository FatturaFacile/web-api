// <copyright file="RevokeContactAreaLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.AreaLinks;

/// <summary>Revokes the personal links of a contact to the member area.</summary>
/// <param name="ContactId">The contact.</param>
public sealed record RevokeContactAreaLinkCommand(Guid ContactId) : IRequest;
