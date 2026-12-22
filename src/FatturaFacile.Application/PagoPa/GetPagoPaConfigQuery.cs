// <copyright file="GetPagoPaConfigQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Reads a PagoPA configuration.</summary>
/// <param name="Id">The configuration.</param>
public sealed record GetPagoPaConfigQuery(Guid Id) : IRequest<PagoPaConfigDto>;
