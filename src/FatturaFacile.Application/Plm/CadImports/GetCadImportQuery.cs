// <copyright file="GetCadImportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Plm.CadImports;

/// <summary>Reads an import session.</summary>
/// <param name="Id">The session.</param>
public sealed record GetCadImportQuery(Guid Id) : IQuery<CadImportDto>;
