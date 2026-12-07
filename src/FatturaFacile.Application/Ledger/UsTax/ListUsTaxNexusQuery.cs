// <copyright file="ListUsTaxNexusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Lists the sales tax nexuses of the tenant by state and start day (Laravel "UsTaxController@nexus").
/// </summary>
public sealed record ListUsTaxNexusQuery : IQuery<IReadOnlyList<UsTaxNexusDto>>;
