// <copyright file="IntercompanyNettingRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The records of the netting.
/// </summary>
/// <param name="Runs">The runs.</param>
/// <param name="Items">The items.</param>
/// <param name="Links">The transaction links.</param>
public sealed record IntercompanyNettingRepositories(
    IRepository<IntercompanyNettingRun> Runs,
    IRepository<IntercompanyNettingItem> Items,
    IRepository<IntercompanyTransactionLink> Links);
