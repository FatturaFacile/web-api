// <copyright file="GetPagoPaDebtPositionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Reads a debt position with its QR code and installments.</summary>
/// <param name="Id">The debt position.</param>
public sealed record GetPagoPaDebtPositionQuery(Guid Id) : IRequest<PagoPaDebtPositionDto>;
