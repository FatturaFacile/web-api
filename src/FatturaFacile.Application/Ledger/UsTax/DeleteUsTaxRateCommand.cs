// <copyright file="DeleteUsTaxRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Deletes a sales tax rate (Laravel "UsTaxController@destroyRate").
/// </summary>
/// <param name="Id">The rate identifier.</param>
public sealed record DeleteUsTaxRateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
