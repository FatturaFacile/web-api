// <copyright file="ApplyTaxRavvedimentoCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Appends the rows of a ravvedimento to a delegation.</summary>
/// <param name="Id">The delegation.</param>
/// <param name="Input">The input.</param>
public sealed record ApplyTaxRavvedimentoCommand(Guid Id, TaxRavvedimentoInput Input) : ICommand<TaxF24Dto>, ITransactionalRequest;
