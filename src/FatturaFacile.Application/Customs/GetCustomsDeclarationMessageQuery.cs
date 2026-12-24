// <copyright file="GetCustomsDeclarationMessageQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Customs;

/// <summary>Gets the message of a declaration for the channel of the company.</summary>
/// <param name="Id">The declaration.</param>
public sealed record GetCustomsDeclarationMessageQuery(Guid Id) : IRequest<CustomsMessage>;
