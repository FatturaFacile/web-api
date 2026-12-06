// <copyright file="DeleteAccountingTemplateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.AccountingTemplates;

/// <summary>
/// Deletes a template of the tenant; a system template cannot be deleted.
/// </summary>
/// <param name="Id">The template identifier.</param>
public sealed record DeleteAccountingTemplateCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
