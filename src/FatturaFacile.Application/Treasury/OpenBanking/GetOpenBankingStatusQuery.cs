// <copyright file="GetOpenBankingStatusQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Reads the configured provider.</summary>
public sealed record GetOpenBankingStatusQuery : IQuery<OpenBankingStatusDto>;
