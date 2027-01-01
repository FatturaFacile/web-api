// <copyright file="ListOwnRfqsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The requests the signed-in supplier was invited to.</summary>
/// <param name="Token">The session token.</param>
public sealed record ListOwnRfqsQuery(string? Token) : IRequest<IReadOnlyList<OwnRfqDto>>;
