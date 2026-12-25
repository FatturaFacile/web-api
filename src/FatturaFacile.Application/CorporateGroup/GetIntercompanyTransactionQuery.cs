// <copyright file="GetIntercompanyTransactionQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CorporateGroup;

/// <summary>Reads an intercompany operation with its documents.</summary>
/// <param name="Id">The operation.</param>
public sealed record GetIntercompanyTransactionQuery(Guid Id) : IQuery<IntercompanyTransactionDetailDto>;
