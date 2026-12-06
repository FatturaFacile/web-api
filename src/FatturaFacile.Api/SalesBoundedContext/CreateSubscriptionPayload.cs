// <copyright file="CreateSubscriptionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Subscriptions;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/subscriptions" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class CreateSubscriptionPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateSubscriptionCommand _command;

    private CreateSubscriptionPayload(JsonFieldReader reader, CreateSubscriptionCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CreateSubscriptionPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSubscriptionCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            ContractCode = reader.ReadString(body, "contract_code"),
            PlanName = reader.ReadString(body, "plan_name"),
            BillingCycle = reader.ReadString(body, "billing_cycle"),
            Currency = reader.ReadString(body, "currency"),
            BaseRecurringAmount = reader.ReadDecimal(body, "base_recurring_amount"),
            ProRataActiveDays = reader.ReadInt(body, "pro_rata_active_days"),
            ProRataPeriodDays = reader.ReadInt(body, "pro_rata_period_days"),
            IndexationType = reader.ReadString(body, "indexation_type"),
            Action = reader.ReadString(body, "action"),
            NewAmount = reader.ReadDecimal(body, "new_amount"),
            IndexRatePct = reader.ReadDecimal(body, "index_rate_pct"),
            ChurnReason = reader.ReadString(body, "churn_reason"),
        };
        return new CreateSubscriptionPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSubscriptionCommand> EnsureTypesAsync(IValidator<CreateSubscriptionCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
