// <copyright file="RmaQueueValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Queue;

/// <summary>
/// The rules the filters of the queue and of its KPI strip share.
/// </summary>
public static class RmaQueueValidation
{
    /// <summary>The longest search term.</summary>
    public const int SearchMaxLength = 100;

    /// <summary>
    /// Checks the filters of the queue.
    /// </summary>
    /// <param name="failures">The failures.</param>
    /// <param name="filter">The filters.</param>
    public static void Check(ICollection<ValidationFailure> failures, RmaQueueFilter filter)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(filter);
        Reject(failures, "status", filter.Status, value => value.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).All(RmaEngineStatuses.IsValid), "The selected status is invalid.");
        Reject(failures, "stage", filter.Stage, value => RmaEngineStatuses.Stages.ContainsKey(value.Trim()), "The selected stage is invalid.");
        Reject(failures, "channel", filter.Channel, value => RmaEngineChannels.All.Contains(value.Trim(), StringComparer.Ordinal), "The selected channel is invalid.");
        Reject(failures, "carrier_code", filter.CarrierCode, value => RmaEngineCarriers.IsSupported(value.Trim()), "The selected carrier code is invalid.");
        Reject(failures, "aging_days", filter.AgingDays, value => int.TryParse(value, NumberStyles.None, CultureInfo.InvariantCulture, out _), "The aging days field must be a whole number.");
        Reject(failures, "legal_entity_id", filter.LegalEntityId, value => Guid.TryParse(value, out _), "The legal entity id field must be a valid UUID.");
        Reject(failures, "fiscal_country", filter.FiscalCountry, value => RmaEngineCountries.All.Contains(value.Trim(), StringComparer.Ordinal), "The selected fiscal country is invalid.");
        Reject(failures, "customer_id", filter.CustomerId, value => Guid.TryParse(value, out _), "The customer id field must be a valid UUID.");
        Reject(failures, "search", filter.Search, value => value.Length <= SearchMaxLength, "The search field must not be greater than 100 characters.");
        Reject(failures, "from", filter.From, value => RmaQueueFilter.TryDay(value, out _), "The from field must match the format Y-m-d.");
        Reject(failures, "to", filter.To, value => RmaQueueFilter.TryDay(value, out _), "The to field must match the format Y-m-d.");
    }

    private static void Reject(ICollection<ValidationFailure> failures, string field, string? value, Func<string, bool> accepts, string message)
    {
        if (!string.IsNullOrWhiteSpace(value) && !accepts(value))
        {
            ContractRules.Add(failures, field, message);
        }
    }
}
