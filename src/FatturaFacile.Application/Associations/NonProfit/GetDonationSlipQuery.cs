// <copyright file="GetDonationSlipQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using MediatR;

namespace FatturaFacile.Application.Associations.NonProfit;

/// <summary>Builds a Swiss QR-bill without an amount for a voluntary donation.</summary>
/// <param name="Message">The message printed on the slip.</param>
public sealed record GetDonationSlipQuery(string? Message) : IRequest<AssociationFileDto>;
