// <copyright file="OverdueSelection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DebtCollection.Dossiers;

/// <summary>The overdue open items of a customer chosen for a Betreibung dossier or a messa in mora.</summary>
/// <param name="Customer">The customer.</param>
/// <param name="Items">The open items, by due date.</param>
/// <param name="Currency">The one currency of the items.</param>
public sealed record OverdueSelection(Contact Customer, IReadOnlyList<ReceivableOpenItem> Items, string Currency);
