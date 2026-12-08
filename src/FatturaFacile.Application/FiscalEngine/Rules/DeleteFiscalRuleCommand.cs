// <copyright file="DeleteFiscalRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.FiscalEngine.Rules;

/// <summary>
/// Deletes a rule of the company.
/// </summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteFiscalRuleCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
