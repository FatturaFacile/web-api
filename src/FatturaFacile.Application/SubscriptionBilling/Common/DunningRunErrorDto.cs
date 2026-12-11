// <copyright file="DunningRunErrorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// An invoice the dunning could not process.
/// </summary>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="Error">What went wrong, cut to 500 characters.</param>
public sealed record DunningRunErrorDto(Guid InvoiceId, string Error);
