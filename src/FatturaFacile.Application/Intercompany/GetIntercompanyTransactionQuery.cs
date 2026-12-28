// <copyright file="GetIntercompanyTransactionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Reads a transaction with its log.
/// </summary>
/// <param name="Id">The transaction.</param>
public sealed record GetIntercompanyTransactionQuery(Guid Id) : IRequest<IntercompanyTransactionDto>;
