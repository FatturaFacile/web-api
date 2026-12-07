// <copyright file="ListUs1099PaymentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Ledger.Us1099;

/// <summary>
/// Lists the 1099 payments of the tenant, the latest first, optionally of one calendar year or one recipient (Laravel
/// "Us1099Controller@payments").
/// </summary>
/// <param name="Year">The calendar year to keep, or <see langword="null"/>.</param>
/// <param name="RecipientId">The recipient to keep, or <see langword="null"/>.</param>
public sealed record ListUs1099PaymentsQuery(int? Year = null, Guid? RecipientId = null) : IQuery<IReadOnlyList<Us1099PaymentDto>>;
