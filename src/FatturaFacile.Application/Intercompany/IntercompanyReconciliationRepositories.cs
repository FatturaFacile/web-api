// <copyright file="IntercompanyReconciliationRepositories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The records of the reconciliation.
/// </summary>
/// <param name="Batches">The batches.</param>
/// <param name="Items">The items.</param>
/// <param name="PartyLinks">The party links.</param>
/// <param name="Links">The transaction links.</param>
public sealed record IntercompanyReconciliationRepositories(
    IRepository<IntercompanyReconciliationBatch> Batches,
    IRepository<IntercompanyReconciliationItem> Items,
    IRepository<IntercompanyPartyLink> PartyLinks,
    IRepository<IntercompanyTransactionLink> Links);
