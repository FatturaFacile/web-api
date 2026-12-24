// <copyright file="ExportTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Generates the package of a validated delegation.</summary>
/// <param name="Id">The delegation.</param>
public sealed record ExportTaxF24Command(Guid Id) : ICommand<TaxF24Dto>, ITransactionalRequest;
