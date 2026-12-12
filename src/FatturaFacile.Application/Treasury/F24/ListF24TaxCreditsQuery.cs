// <copyright file="ListF24TaxCreditsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.F24;

/// <summary>Lists the credit register, latest year first.</summary>
public sealed record ListF24TaxCreditsQuery : IQuery<IReadOnlyList<F24TaxCreditDto>>;
