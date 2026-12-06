// <copyright file="UpdateToleranceRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Updates a tolerance rule (Laravel "InvoiceMatchToleranceRuleController::update").
/// </summary>
/// <param name="Id">The rule.</param>
/// <param name="Input">The values of the rule.</param>
public sealed record UpdateToleranceRuleCommand(Guid Id, ToleranceRuleInput Input) : ICommand<InvoiceMatchToleranceRuleDto>, ITransactionalRequest;
