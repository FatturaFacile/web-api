// <copyright file="ListEnasarcoPrincipalStatementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Lists the ENASARCO principal statements of a quarter (Laravel "EnasarcoController@principalStatements").
/// </summary>
/// <param name="Year">The year.</param>
/// <param name="Quarter">The quarter (1 to 4).</param>
public sealed record ListEnasarcoPrincipalStatementsQuery(int? Year, int? Quarter) : IQuery<IReadOnlyList<EnasarcoPrincipalStatementDto>>;
