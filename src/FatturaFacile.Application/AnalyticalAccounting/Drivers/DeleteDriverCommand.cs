// <copyright file="DeleteDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AnalyticalAccounting.Drivers;

/// <summary>Deletes an allocation driver; a system driver cannot be deleted.</summary>
/// <param name="Id">The driver.</param>
public sealed record DeleteDriverCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
