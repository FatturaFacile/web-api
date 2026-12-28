// <copyright file="GetOaiStoreEventQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Reads a journaled store action.</summary>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiStoreEventQuery(Guid Id) : IRequest<OaiStoreEventDto>;
