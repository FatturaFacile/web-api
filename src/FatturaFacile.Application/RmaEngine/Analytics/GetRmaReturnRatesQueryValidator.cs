// <copyright file="GetRmaReturnRatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.RmaEngine.Queue;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Analytics;

/// <summary>
/// Checks the filters of the return rate analytics.
/// </summary>
public sealed class GetRmaReturnRatesQueryValidator : AbstractValidator<GetRmaReturnRatesQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetRmaReturnRatesQueryValidator"/> class.
    /// </summary>
    public GetRmaReturnRatesQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var failures = new List<ValidationFailure>();
            Reject(failures, "from", query.From, value => RmaQueueFilter.TryDay(value, out _), "The from field must match the format Y-m-d.");
            Reject(failures, "to", query.To, value => RmaQueueFilter.TryDay(value, out _), "The to field must match the format Y-m-d.");
            Reject(failures, "legal_entity_id", query.LegalEntityId, value => Guid.TryParse(value, out _), "The legal entity id field must be a valid UUID.");
            Reject(failures, "channel", query.Channel, value => RmaEngineChannels.All.Contains(value.Trim(), StringComparer.Ordinal), "The selected channel is invalid.");
            Reject(failures, "supplier_id", query.SupplierId, value => Guid.TryParse(value, out _), "The supplier id field must be a valid UUID.");
            Reject(failures, "product_id", query.ProductId, value => Guid.TryParse(value, out _), "The product id field must be a valid UUID.");
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Reject(ICollection<ValidationFailure> failures, string field, string? value, Func<string, bool> accepts, string message)
    {
        if (!string.IsNullOrWhiteSpace(value) && !accepts(value))
        {
            ContractRules.Add(failures, field, message);
        }
    }
}
