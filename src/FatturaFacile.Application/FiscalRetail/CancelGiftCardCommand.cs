// <copyright file="CancelGiftCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Cancels a card: its balance can no longer be spent.</summary>
/// <param name="Id">The card.</param>
public sealed record CancelGiftCardCommand(Guid Id) : IRequest<GiftCardDto>;
