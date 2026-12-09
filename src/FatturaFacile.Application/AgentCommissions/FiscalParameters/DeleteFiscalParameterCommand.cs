// <copyright file="DeleteFiscalParameterCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AgentCommissions.FiscalParameters;

/// <summary>
/// Removes an override of the company, so that the statutory default applies again. A statutory default cannot be removed.
/// </summary>
/// <param name="Id">The override.</param>
public sealed record DeleteFiscalParameterCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
