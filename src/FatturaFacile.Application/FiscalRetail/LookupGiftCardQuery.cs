// <copyright file="LookupGiftCardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The balance and status of a card.</summary>
/// <param name="Code">The code.</param>
public sealed record LookupGiftCardQuery(string Code) : IRequest<GiftCardDto>;
