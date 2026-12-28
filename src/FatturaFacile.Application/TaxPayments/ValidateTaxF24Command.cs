// <copyright file="ValidateTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Runs every check: a clean delegation becomes validated, otherwise it goes back to draft.</summary>
/// <param name="Id">The delegation.</param>
public sealed record ValidateTaxF24Command(Guid Id) : ICommand<TaxF24ValidationDto>, ITransactionalRequest;
