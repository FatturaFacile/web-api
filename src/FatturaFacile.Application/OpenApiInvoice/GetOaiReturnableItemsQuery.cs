// <copyright file="GetOaiReturnableItemsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using MediatR;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>Lists the products of an e-receipt that can still be returned.</summary>
/// <param name="Segment">The URL segment of the kind.</param>
/// <param name="Id">The identifier.</param>
public sealed record GetOaiReturnableItemsQuery(string Segment, Guid Id) : IRequest<IReadOnlyList<JsonElement>>;
