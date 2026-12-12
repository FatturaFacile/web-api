// <copyright file="GetOpenBankingAccountQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Treasury.OpenBanking;

/// <summary>Reads the balance and the movements of a consented account.</summary>
/// <param name="ConsentId">The consent.</param>
/// <param name="From">The first day, thirty days ago when left out.</param>
/// <param name="To">The last day, today when left out.</param>
public sealed record GetOpenBankingAccountQuery(Guid ConsentId, string? From, string? To) : IQuery<OpenBankingAccountDto>;
