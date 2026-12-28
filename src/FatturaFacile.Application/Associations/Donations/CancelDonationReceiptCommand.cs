// <copyright file="CancelDonationReceiptCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Cancels a donation receipt; it keeps its number.</summary>
/// <param name="Id">The receipt.</param>
/// <param name="Reason">Why.</param>
public sealed record CancelDonationReceiptCommand(
    Guid Id,
    string? Reason) : IRequest<DonationReceiptDto>;
