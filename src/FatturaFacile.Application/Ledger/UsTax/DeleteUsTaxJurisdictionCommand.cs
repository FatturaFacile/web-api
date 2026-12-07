// <copyright file="DeleteUsTaxJurisdictionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Deletes a sales tax jurisdiction and its rates (Laravel "UsTaxController@destroyJurisdiction").
/// </summary>
/// <param name="Id">The jurisdiction identifier.</param>
public sealed record DeleteUsTaxJurisdictionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
