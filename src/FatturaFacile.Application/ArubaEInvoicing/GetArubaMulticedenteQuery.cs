// <copyright file="GetArubaMulticedenteQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Shows a company of the account, aligned with Aruba first.</summary>
/// <param name="Id">The company.</param>
public sealed record GetArubaMulticedenteQuery(Guid Id) : IRequest<ArubaMulticedenteDto>;
