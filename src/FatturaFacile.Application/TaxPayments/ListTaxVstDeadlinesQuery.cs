// <copyright file="ListTaxVstDeadlinesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Lists the open payment and refund claim deadlines, nearest first.</summary>
public sealed record ListTaxVstDeadlinesQuery : IQuery<IReadOnlyList<TaxVstDeadlineDto>>;
