// <copyright file="CreateToleranceRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Creates a tolerance rule (Laravel "InvoiceMatchToleranceRuleController::store").
/// </summary>
/// <param name="Input">The values of the rule.</param>
public sealed record CreateToleranceRuleCommand(ToleranceRuleInput Input) : ICommand<InvoiceMatchToleranceRuleDto>, ITransactionalRequest;
