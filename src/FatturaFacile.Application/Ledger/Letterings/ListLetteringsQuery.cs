// <copyright file="ListLetteringsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Letterings;

/// <summary>
/// Lists the letterings of the tenant (Laravel "JournalLetteringController@index").
/// </summary>
/// <param name="AccountId">The account filter, if any.</param>
public sealed record ListLetteringsQuery(Guid? AccountId) : IQuery<IReadOnlyList<LetteringDto>>;
