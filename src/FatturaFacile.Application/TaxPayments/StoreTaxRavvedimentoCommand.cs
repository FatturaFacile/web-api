// <copyright file="StoreTaxRavvedimentoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Stores a ravvedimento calculation.</summary>
/// <param name="Input">The input.</param>
public sealed record StoreTaxRavvedimentoCommand(TaxRavvedimentoInput Input) : ICommand<TaxRavvedimentoCalculationDto>, ITransactionalRequest;
