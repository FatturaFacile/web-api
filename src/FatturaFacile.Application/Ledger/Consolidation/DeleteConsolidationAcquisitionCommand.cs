// <copyright file="DeleteConsolidationAcquisitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Deletes an acquisition with its fair value adjustments and impairments (Laravel "ConsolidationInputController@destroyAcquisition").
/// </summary>
/// <param name="Id">The acquisition to delete.</param>
public sealed record DeleteConsolidationAcquisitionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
