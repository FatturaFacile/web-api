// <copyright file="DeleteToleranceRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Deletes a tolerance rule; earlier runs keep the tolerance they were evaluated with (Laravel "InvoiceMatchToleranceRuleController::destroy").
/// </summary>
/// <param name="Id">The rule.</param>
public sealed record DeleteToleranceRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
