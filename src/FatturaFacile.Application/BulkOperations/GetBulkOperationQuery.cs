// <copyright file="GetBulkOperationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.BulkOperations;

/// <summary>Gets one operation.</summary>
/// <param name="Id">The operation.</param>
public sealed record GetBulkOperationQuery(Guid Id) : IRequest<BulkOperationDto>;
