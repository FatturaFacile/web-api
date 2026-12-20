// <copyright file="GetArubaEsitoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>Shows an answer of the buyer.</summary>
/// <param name="Id">The answer.</param>
public sealed record GetArubaEsitoQuery(Guid Id) : IRequest<ArubaEsitoDto>;
