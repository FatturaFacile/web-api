// <copyright file="LinkedDocumentsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>What a merge would move.</summary>
/// <param name="Invoices">Invoices.</param>
/// <param name="Orders">Orders.</param>
/// <param name="LedgerEntries">Ledger entries.</param>
/// <param name="Other">Other rows.</param>
/// <param name="Contacts">Contact persons.</param>
/// <param name="Addresses">Addresses.</param>
public sealed record LinkedDocumentsDto(int Invoices, int Orders, int LedgerEntries, int Other, int Contacts, int Addresses);
