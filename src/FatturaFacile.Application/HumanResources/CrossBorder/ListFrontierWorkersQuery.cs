// <copyright file="ListFrontierWorkersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.CrossBorder;

/// <summary>
/// Lists the cross-border commuters of the company ("GET /api/v1/hr/frontalieri").
/// </summary>
public sealed record ListFrontierWorkersQuery : IQuery<IReadOnlyList<FrontierWorkerDto>>;
