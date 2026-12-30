// <copyright file="DeleteIntercompanyPartyLinkCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Removes a party link.
/// </summary>
/// <param name="Id">The party link.</param>
public sealed record DeleteIntercompanyPartyLinkCommand(Guid Id) : IRequest;
