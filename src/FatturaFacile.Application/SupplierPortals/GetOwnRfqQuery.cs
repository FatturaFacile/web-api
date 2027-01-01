// <copyright file="GetOwnRfqQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>One of the requests of the signed-in supplier.</summary>
/// <param name="Token">The session token.</param>
/// <param name="RfqId">The request.</param>
public sealed record GetOwnRfqQuery(string? Token, Guid RfqId) : IRequest<OwnRfqDetailDto>;
