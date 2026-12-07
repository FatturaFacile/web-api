// <copyright file="ListSssSectorsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.SwissVat.Setup;

/// <summary>
/// Lists the flat rate sectors ("GET /api/v1/swiss-vat/sss-sectors").
/// </summary>
public sealed record ListSssSectorsQuery : IQuery<IReadOnlyList<SssSectorDto>>;
