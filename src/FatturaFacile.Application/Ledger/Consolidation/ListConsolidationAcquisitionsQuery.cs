// <copyright file="ListConsolidationAcquisitionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Lists the acquisitions of a group with their fair value adjustments and impairments (Laravel "ConsolidationInputController@indexAcquisitions").
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record ListConsolidationAcquisitionsQuery(Guid GroupId) : IQuery<IReadOnlyList<ConsolidationAcquisitionDto>>;
