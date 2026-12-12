// <copyright file="ListOpenBankingConnectionsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Lists the consents with their latest pull, the newest first.</summary>
public sealed record ListOpenBankingConnectionsQuery : IQuery<IReadOnlyList<OpenBankingConnectionDto>>;
