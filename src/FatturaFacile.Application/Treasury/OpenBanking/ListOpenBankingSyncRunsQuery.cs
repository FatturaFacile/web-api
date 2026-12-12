// <copyright file="ListOpenBankingSyncRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Lists the latest pulls, the newest first.</summary>
public sealed record ListOpenBankingSyncRunsQuery : IQuery<IReadOnlyList<OpenBankingSyncRunDto>>;
