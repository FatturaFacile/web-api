// <copyright file="GetTaxF24Query.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Gets a delegation with its open issues.</summary>
/// <param name="Id">The delegation.</param>
public sealed record GetTaxF24Query(Guid Id) : IRequest<TaxF24DetailDto>;
