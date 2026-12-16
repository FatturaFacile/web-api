// <copyright file="ProposalData.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DebtCollection.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DebtCollection;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Proposals;

/// <summary>What the proposal is built from: the open items in range and everything known about them.</summary>
/// <param name="AsOf">The day the proposal is built for.</param>
/// <param name="CompanyCountry">The country of the company.</param>
/// <param name="Items">The open items, by due date.</param>
/// <param name="Contacts">Their customers.</param>
/// <param name="Cases">Their dunning cases.</param>
/// <param name="Holds">The holds in force.</param>
/// <param name="Posted">The interest already posted on each item.</param>
public sealed record ProposalData(
    DateOnly AsOf,
    string CompanyCountry,
    IReadOnlyList<ReceivableOpenItem> Items,
    IReadOnlyDictionary<Guid, Contact> Contacts,
    IReadOnlyDictionary<Guid, DunningCase> Cases,
    IReadOnlyList<DunningHold> Holds,
    IReadOnlyDictionary<Guid, decimal> Posted);
