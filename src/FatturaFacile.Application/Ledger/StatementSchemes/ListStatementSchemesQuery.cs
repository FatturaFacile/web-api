// <copyright file="ListStatementSchemesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.StatementSchemes;

/// <summary>
/// Lists the statement schemes of the tenant by name, with their rows (Laravel "StatementSchemeController@index").
/// </summary>
public sealed record ListStatementSchemesQuery : IQuery<IReadOnlyList<StatementSchemeDto>>;
