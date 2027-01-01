// <copyright file="ListOwnBankChangesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The bank detail changes of the signed-in supplier.</summary>
/// <param name="Bearer">The session token.</param>
public sealed record ListOwnBankChangesQuery(string? Bearer) : IRequest<IReadOnlyList<OwnBankChangeDto>>;
