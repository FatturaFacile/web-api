// <copyright file="LookupPosGiftCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Looks a gift card up.</summary>
/// <param name="Code">The card code.</param>
public sealed record LookupPosGiftCardCommand(string? Code) : IRequest<PosGiftCardDto>;
