// <copyright file="DunningRunResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// The outcome of the daily dunning of the company.
/// </summary>
/// <param name="RetriesAnnounced">The collection retries that were due and are announced.</param>
/// <param name="Escalations">The cases raised to a higher level.</param>
/// <param name="Resolved">The cases closed because the invoice is paid.</param>
/// <param name="Errors">The invoices the dunning could not process.</param>
public sealed record DunningRunResultDto(int RetriesAnnounced, int Escalations, int Resolved, IReadOnlyList<DunningRunErrorDto> Errors);
