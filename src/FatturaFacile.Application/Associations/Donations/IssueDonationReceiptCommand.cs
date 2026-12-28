// <copyright file="IssueDonationReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Issues the numbered receipt of a donation.</summary>
/// <param name="DonationId">The donation.</param>
public sealed record IssueDonationReceiptCommand(
    Guid DonationId) : IRequest<DonationReceiptDto>;
