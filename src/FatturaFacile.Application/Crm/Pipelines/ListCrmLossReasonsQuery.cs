// <copyright file="ListCrmLossReasonsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Pipelines;

/// <summary>Lists the loss reasons.</summary>
public sealed record ListCrmLossReasonsQuery() : IQuery<IReadOnlyList<CrmLossReasonDto>>;
