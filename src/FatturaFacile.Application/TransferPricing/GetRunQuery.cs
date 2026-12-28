// <copyright file="GetRunQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>A run with its distribution, invoices and cost sources.</summary>
/// <param name="Id">The run.</param>
public sealed record GetRunQuery(Guid Id) : IQuery<RunDetailDto>;
