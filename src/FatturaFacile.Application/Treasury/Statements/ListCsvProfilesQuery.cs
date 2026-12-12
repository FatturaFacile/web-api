// <copyright file="ListCsvProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Lists the saved CSV statement profiles of the tenant by name.
/// </summary>
public sealed record ListCsvProfilesQuery : IQuery<IReadOnlyList<CsvProfileDto>>;
