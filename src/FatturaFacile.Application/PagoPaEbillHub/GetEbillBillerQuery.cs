// <copyright file="GetEbillBillerQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>Reads a biller profile.</summary>
/// <param name="Id">The biller profile.</param>
public sealed record GetEbillBillerQuery(Guid Id) : IRequest<EbillBillerDto>;
