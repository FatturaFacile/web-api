// <copyright file="DeleteStatementSchemeCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Deletes a statement scheme and its rows (Laravel "StatementSchemeController@destroy").
/// </summary>
/// <param name="Id">The scheme identifier.</param>
public sealed record DeleteStatementSchemeCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
