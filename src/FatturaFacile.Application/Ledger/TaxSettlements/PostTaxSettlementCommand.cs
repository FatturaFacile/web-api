// <copyright file="PostTaxSettlementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// Posts the settlement entry of a calculated VAT settlement and returns the entry (Laravel "TaxSettlementController@post").
/// </summary>
/// <param name="Id">The settlement identifier.</param>
public sealed record PostTaxSettlementCommand(Guid Id) : ICommand<JournalDto>, ITransactionalRequest;
