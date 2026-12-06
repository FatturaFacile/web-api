// <copyright file="DeleteAlertCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// Deletes an alert ("DELETE /api/v1/alerts/{id}").
/// </summary>
/// <param name="Id">The alert identifier.</param>
public sealed record DeleteAlertCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
