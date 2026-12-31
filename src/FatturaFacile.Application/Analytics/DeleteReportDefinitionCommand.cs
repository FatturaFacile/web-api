// <copyright file="DeleteReportDefinitionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Analytics;

/// <summary>Deletes a saved report.</summary>
/// <param name="Id">The identifier.</param>
public sealed record DeleteReportDefinitionCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
