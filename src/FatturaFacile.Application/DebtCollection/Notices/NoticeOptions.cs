// <copyright file="NoticeOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DebtCollection.Notices;

/// <summary>How the notices of a generation are sent and charged.</summary>
/// <param name="Channel">The channel.</param>
/// <param name="Locale">The language asked for, if any.</param>
/// <param name="PostCharges">Whether the interest and the fee are posted to the customer ledger.</param>
public sealed record NoticeOptions(string Channel, string? Locale, bool PostCharges);
