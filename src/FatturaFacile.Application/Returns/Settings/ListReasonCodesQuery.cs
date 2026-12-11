// <copyright file="ListReasonCodesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Returns.Settings;

/// <summary>
/// Lists the reason codes of the company ("GET /api/v1/returns/reason-codes").
/// </summary>
/// <param name="ActiveOnly">Whether only the codes a new return can use are listed.</param>
public sealed record ListReasonCodesQuery(bool ActiveOnly) : IQuery<IReadOnlyList<ReasonCodeDto>>;
