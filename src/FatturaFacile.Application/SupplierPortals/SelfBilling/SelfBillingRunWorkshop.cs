// <copyright file="SelfBillingRunWorkshop.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sdi.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SwissVat;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>What the billing runs work with.</summary>
/// <param name="Store">The records.</param>
/// <param name="Sources">The billable records.</param>
/// <param name="Parties">The parties.</param>
/// <param name="Renderer">The documents.</param>
/// <param name="Files">The stored files.</param>
/// <param name="History">The history.</param>
/// <param name="Lock">The row locks.</param>
/// <param name="Progressive">The SDI progressive.</param>
/// <param name="Gateway">The SDI channel.</param>
/// <param name="SwissCodes">The VAT codes of the company.</param>
public sealed record SelfBillingRunWorkshop(
    SelfBillingStore Store,
    SelfBillingSources Sources,
    SelfBillingParties Parties,
    SelfBillingRenderer Renderer,
    SelfBillingFiles Files,
    SelfBillingHistory History,
    ISelfBillingLock Lock,
    ISdiProgressiveSequence Progressive,
    ISdiGateway Gateway,
    IRepository<SwissVatTaxCode> SwissCodes);
