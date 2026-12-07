// <copyright file="ListEnasarcoParametersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Enasarco;

/// <summary>
/// Lists the ENASARCO parameters of the tenant, latest year first (Laravel "EnasarcoController@parameters").
/// </summary>
public sealed record ListEnasarcoParametersQuery : IQuery<IReadOnlyList<EnasarcoParameterDto>>;
