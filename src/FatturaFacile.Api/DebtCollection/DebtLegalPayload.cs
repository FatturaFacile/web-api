// <copyright file="DebtLegalPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DebtCollection.Dashboard;
using FatturaFacile.Application.DebtCollection.Dossiers;
using FatturaFacile.Application.DebtCollection.Exclusions;
using FatturaFacile.Application.DebtCollection.MessaInMora;
using FatturaFacile.Application.DebtCollection.PaymentPlans;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DebtCollection;

/// <summary>Reads the bodies and the query strings of the legal side of the dunning module: dossiers, messa in mora, exclusions and payment plans.</summary>
public static class DebtLegalPayload
{
    /// <summary>Reads the query of the dashboard.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static GetDashboardQuery Dashboard(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new GetDashboardQuery { AsOf = Text(query, "as_of") };
    }

    /// <summary>Reads the query of the list of dossiers.</summary>
    /// <param name="grid">The paging and sorting of the grid.</param>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListDossiersQuery Dossiers(GridRequest grid, IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListDossiersQuery(grid, Text(query, "customer_id"));
    }

    /// <summary>Reads the query of the list of exclusions.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListExclusionsQuery Exclusions(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListExclusionsQuery(new ExclusionFilters { CustomerId = Text(query, "customer_id"), Active = Text(query, "active") });
    }

    /// <summary>Reads the query of the list of payment plans.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListPaymentPlansQuery Plans(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListPaymentPlansQuery { CustomerId = Text(query, "customer_id") };
    }

    /// <summary>Reads the request to generate a dossier.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<GenerateDossierCommand> DossierAsync(JsonElement body, IValidator<GenerateDossierCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateDossierCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ReceivableItemIds = reader.ReadStringList(body, "receivable_item_ids"),
            OfficeId = reader.ReadGuid(body, "office_id"),
            Locale = reader.ReadString(body, "locale"),
            AsOf = reader.ReadDateOnly(body, "as_of"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to issue a messa in mora.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<IssueMessaInMoraCommand> MessaInMoraAsync(JsonElement body, IValidator<IssueMessaInMoraCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueMessaInMoraCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ReceivableItemIds = reader.ReadStringList(body, "receivable_item_ids"),
            SendPec = reader.ReadBoolean(body, "send_pec"),
            Locale = reader.ReadString(body, "locale"),
            AsOf = reader.ReadDateOnly(body, "as_of"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to exclude a customer or an item from dunning.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateExclusionCommand> ExclusionAsync(JsonElement body, IValidator<CreateExclusionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateExclusionCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ReceivableItemId = reader.ReadGuid(body, "receivable_item_id"),
            Type = reader.ReadString(body, "type"),
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to lift an exclusion.</summary>
    /// <param name="id">The exclusion.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ReleaseExclusionCommand> ReleaseAsync(Guid id, JsonElement body, IValidator<ReleaseExclusionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReleaseExclusionCommand { Id = id, Note = reader.ReadString(body, "note") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new payment plan.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePaymentPlanCommand> PlanAsync(JsonElement body, IValidator<CreatePaymentPlanCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePaymentPlanCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            Currency = reader.ReadString(body, "currency"),
            TotalAmount = reader.ReadDecimal(body, "total_amount"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ReceivableItemIds = reader.ReadStringList(body, "receivable_item_ids"),
            Installments = Installments(reader, body),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<string?> Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && values.Count > 0 && !string.IsNullOrEmpty(values[0])
            ? new Optional<string?>(values[0])
            : default;

    private static Optional<IReadOnlyList<PlanInstallmentFields>?> Installments(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "installments");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<PlanInstallmentFields>? installments = raw.Value?.Select((item, index) => Installment(reader, item, index)).ToList();
        return new Optional<IReadOnlyList<PlanInstallmentFields>?>(installments);
    }

    private static PlanInstallmentFields Installment(JsonFieldReader reader, JsonElement item, int index)
    {
        string Key(string field) => "installments." + index.ToString(CultureInfo.InvariantCulture) + "." + field;
        return new PlanInstallmentFields
        {
            DueDate = reader.ReadDateOnly(item, "due_date", Key("due_date")),
            Amount = reader.ReadDecimal(item, "amount", Key("amount")),
        };
    }
}
