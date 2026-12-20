// <copyright file="GetEbillHubTransmissionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Reads a transmission of the eBill hub with its trail.</summary>
/// <param name="Id">The transmission.</param>
public sealed record GetEbillHubTransmissionQuery(Guid Id) : IRequest<EbillHubTransmissionDto>;
