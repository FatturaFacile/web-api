// <copyright file="IssueGiftCardCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Issues a gift card, voucher or store credit.</summary>
/// <param name="Type">The kind.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Code">The code; generated when empty.</param>
/// <param name="ContactId">The holder.</param>
/// <param name="ExpiresAt">The expiry.</param>
public sealed record IssueGiftCardCommand(string? Type, decimal? Amount, string? Code, Guid? ContactId, DateTimeOffset? ExpiresAt) : IRequest<GiftCardDto>;
