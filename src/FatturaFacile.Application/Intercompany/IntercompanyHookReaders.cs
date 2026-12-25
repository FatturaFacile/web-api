// <copyright file="IntercompanyHookReaders.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The records the hooks read. The party links and the transaction links belong to the tenant of the group, which is not the
/// tenant that posts, so they are searched across tenants by the entity and the document that raised the signal.
/// </summary>
/// <param name="PartyLinks">The party links of any tenant.</param>
/// <param name="Links">The transaction links of any tenant.</param>
/// <param name="TrackedLinks">The transaction links of the active tenant.</param>
/// <param name="Invoices">The issued documents.</param>
/// <param name="Groups">The groups.</param>
/// <param name="Scope">The entities of a group.</param>
/// <param name="Settings">The group settings.</param>
public sealed record IntercompanyHookReaders(
    ICrossTenantReader<IntercompanyPartyLink> PartyLinks,
    ICrossTenantReader<IntercompanyTransactionLink> Links,
    IRepository<IntercompanyTransactionLink> TrackedLinks,
    IRepository<Invoice> Invoices,
    IRepository<ConsolidationGroup> Groups,
    IntercompanyGroupScope Scope,
    IntercompanySettingsStore Settings);
