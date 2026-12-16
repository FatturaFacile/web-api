// <copyright file="DebtCollectionPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DebtCollection.Calculation;
using FatturaFacile.Application.DebtCollection.InterestRates;
using FatturaFacile.Application.DebtCollection.Offices;
using FatturaFacile.Application.DebtCollection.Policies;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DebtCollection;

/// <summary>Reads the JSON bodies of the dunning forms, reporting values of the wrong type with the validation errors.</summary>
public static class DebtCollectionPayload
{
    /// <summary>Reads a new dunning policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreatePolicyCommand> PolicyAsync(JsonElement body, IValidator<CreatePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePolicyCommand
        {
            Name = reader.ReadString(body, "name"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Currency = reader.ReadString(body, "currency"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            MinOverdueAmount = reader.ReadDecimal(body, "min_overdue_amount"),
            InterestBasis = reader.ReadString(body, "interest_basis"),
            ContractualRatePercent = reader.ReadDecimal(body, "contractual_rate_percent"),
            Levels = Levels(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the replacement of a dunning policy.</summary>
    /// <param name="id">The policy.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdatePolicyCommand> PolicyChangeAsync(Guid id, JsonElement body, IValidator<UpdatePolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdatePolicyCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Currency = reader.ReadString(body, "currency"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            MinOverdueAmount = reader.ReadDecimal(body, "min_overdue_amount"),
            InterestBasis = reader.ReadString(body, "interest_basis"),
            ContractualRatePercent = reader.ReadDecimal(body, "contractual_rate_percent"),
            Levels = Levels(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new interest rate period.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateInterestRateCommand> RateAsync(JsonElement body, IValidator<CreateInterestRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateInterestRateCommand
        {
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Kind = reader.ReadString(body, "kind"),
            BaseRatePercent = reader.ReadDecimal(body, "base_rate_percent"),
            MarkupPercent = reader.ReadDecimal(body, "markup_percent"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the replacement of an interest rate period.</summary>
    /// <param name="id">The rate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateInterestRateCommand> RateChangeAsync(Guid id, JsonElement body, IValidator<UpdateInterestRateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateInterestRateCommand
        {
            Id = id,
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            Kind = reader.ReadString(body, "kind"),
            BaseRatePercent = reader.ReadDecimal(body, "base_rate_percent"),
            MarkupPercent = reader.ReadDecimal(body, "markup_percent"),
            EffectiveFrom = reader.ReadDateOnly(body, "effective_from"),
            EffectiveTo = reader.ReadDateOnly(body, "effective_to"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new enforcement office.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateOfficeCommand> OfficeAsync(JsonElement body, IValidator<CreateOfficeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateOfficeCommand
        {
            Name = reader.ReadString(body, "name"),
            PostalCodeFrom = reader.ReadString(body, "postal_code_from"),
            PostalCodeTo = reader.ReadString(body, "postal_code_to"),
            Address = reader.ReadString(body, "address"),
            PostalCode = reader.ReadString(body, "postal_code"),
            City = reader.ReadString(body, "city"),
            Canton = reader.ReadString(body, "canton"),
            Email = reader.ReadString(body, "email"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the replacement of an enforcement office.</summary>
    /// <param name="id">The office.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateOfficeCommand> OfficeChangeAsync(Guid id, JsonElement body, IValidator<UpdateOfficeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateOfficeCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            PostalCodeFrom = reader.ReadString(body, "postal_code_from"),
            PostalCodeTo = reader.ReadString(body, "postal_code_to"),
            Address = reader.ReadString(body, "address"),
            PostalCode = reader.ReadString(body, "postal_code"),
            City = reader.ReadString(body, "city"),
            Canton = reader.ReadString(body, "canton"),
            Email = reader.ReadString(body, "email"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an interest calculation request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<CalculateInterestQuery> CalculationAsync(JsonElement body, IValidator<CalculateInterestQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new CalculateInterestQuery
        {
            ReceivableItemId = reader.ReadGuid(body, "receivable_item_id"),
            Amount = reader.ReadDecimal(body, "amount"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Currency = reader.ReadString(body, "currency"),
            Jurisdiction = reader.ReadString(body, "jurisdiction"),
            AsOf = reader.ReadDateOnly(body, "as_of"),
            Level = reader.ReadInt(body, "level"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<PolicyLevelInput>?> Levels(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "levels");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<PolicyLevelInput>? levels = raw.Value?.Select((item, index) => Level(reader, item, index)).ToList();
        return new Optional<IReadOnlyList<PolicyLevelInput>?>(levels);
    }

    private static PolicyLevelInput Level(JsonFieldReader reader, JsonElement item, int index)
    {
        string Key(string field) => "levels." + index.ToString(CultureInfo.InvariantCulture) + "." + field;
        return new PolicyLevelInput
        {
            Level = reader.ReadInt(item, "level", Key("level")),
            MinDaysOverdue = reader.ReadInt(item, "min_days_overdue", Key("min_days_overdue")),
            WaitDays = reader.ReadInt(item, "wait_days", Key("wait_days")),
            DeadlineDays = reader.ReadInt(item, "deadline_days", Key("deadline_days")),
            FeeAmount = reader.ReadDecimal(item, "fee_amount", Key("fee_amount")),
            ChargeInterest = reader.ReadBoolean(item, "charge_interest", Key("charge_interest")),
            Channels = reader.ReadStringList(item, "channels"),
            LegalWarning = reader.ReadBoolean(item, "legal_warning", Key("legal_warning")),
            IsActive = reader.ReadBoolean(item, "is_active", Key("is_active")),
        };
    }
}
