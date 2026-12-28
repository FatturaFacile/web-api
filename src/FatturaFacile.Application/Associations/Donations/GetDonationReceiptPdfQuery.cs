// <copyright file="GetDonationReceiptPdfQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.Donations;

/// <summary>Prints a donation receipt.</summary>
/// <param name="Id">The receipt.</param>
public sealed record GetDonationReceiptPdfQuery(Guid Id) : IRequest<AssociationFileDto>;
