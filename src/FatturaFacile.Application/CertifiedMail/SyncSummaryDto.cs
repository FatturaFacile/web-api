// <copyright file="SyncSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// What a mailbox poll did.
/// </summary>
/// <param name="Fetched">Items read.</param>
/// <param name="NewMessages">Messages stored.</param>
/// <param name="Receipts">Receipts attached.</param>
/// <param name="Errors">Error keys.</param>
public sealed record SyncSummaryDto(int Fetched, int NewMessages, int Receipts, IReadOnlyList<string> Errors);
