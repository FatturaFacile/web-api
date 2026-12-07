// <copyright file="DeleteIntragroupDividendCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes an intragroup dividend (Laravel "ConsolidationInputController@destroyDividend").
/// </summary>
/// <param name="Id">The dividend to delete.</param>
public sealed record DeleteIntragroupDividendCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
