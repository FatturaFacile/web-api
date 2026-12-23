// <copyright file="GetPagoPaFdrFlowQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.PagoPa;

/// <summary>Gets a flow of the settlement with its payment lines.</summary>
/// <param name="Id">The flow.</param>
public sealed record GetPagoPaFdrFlowQuery(Guid Id) : IRequest<PagoPaFdrFlowDto>;
