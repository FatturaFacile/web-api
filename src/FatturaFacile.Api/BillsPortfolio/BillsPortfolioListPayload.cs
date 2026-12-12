// <copyright file="BillsPortfolioListPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BillsPortfolio.Lists;
using FluentValidation;

namespace FatturaFacile.Api.BillsPortfolio;

/// <summary>Reads the bodies of the list and castelletto routes.</summary>
public static class BillsPortfolioListPayload
{
    /// <summary>Reads a simulation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<QuoteDiscountListQuery> QuoteAsync(JsonElement body, IValidator<QuoteDiscountListQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new QuoteDiscountListQuery(Request(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads a new list.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateDiscountListCommand> CreateAsync(JsonElement body, IValidator<CreateDiscountListCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new CreateDiscountListCommand(Request(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads a cheque deposit.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DepositChecksCommand> DepositAsync(JsonElement body, IValidator<DepositChecksCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        return reader.EnsureTypesAsync(new DepositChecksCommand(Request(reader, body)), validator, cancellationToken);
    }

    /// <summary>Reads a bank credit.</summary>
    /// <param name="id">The list.</param>
    /// <param name="body">The body.</param>
    /// <param name="validators">The validators.</param>
    /// <returns>The command.</returns>
    public static CreditDiscountListCommand Credit(Guid id, JsonElement body, IEnumerable<IValidator<CreditDiscountListCommand>> validators)
    {
        ArgumentNullException.ThrowIfNull(validators);
        var reader = new JsonFieldReader();
        var command = new CreditDiscountListCommand { Id = id, CreditedAt = reader.ReadDateOnly(body, "credited_at") };
        return reader.EnsureTypes(command, validators.FirstOrDefault() ?? new InlineValidator<CreditDiscountListCommand>());
    }

    /// <summary>Reads a maturity.</summary>
    /// <param name="id">The list.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SettleDiscountListCommand> SettleAsync(Guid id, JsonElement body, IValidator<SettleDiscountListCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SettleDiscountListCommand
        {
            Id = id,
            SettledAt = reader.ReadDateOnly(body, "settled_at"),
            EffectIds = reader.ReadStringList(body, "effect_ids"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a ceiling.</summary>
    /// <param name="bankAccountId">The bank account.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SetCastellettoCeilingCommand> CeilingAsync(Guid bankAccountId, JsonElement body, IValidator<SetCastellettoCeilingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SetCastellettoCeilingCommand { BankAccountId = bankAccountId, Ceiling = reader.ReadDecimal(body, "fido_castelletto_sbf_sconto") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static DiscountListRequest Request(JsonFieldReader reader, JsonElement body) => new()
    {
        ListType = reader.ReadString(body, "list_type"),
        CompanyBankAccountId = reader.ReadGuid(body, "company_bank_account_id"),
        EffectIds = reader.ReadStringList(body, "effect_ids"),
        PresentationDate = reader.ReadDateOnly(body, "presentation_date"),
        DiscountRatePercentage = reader.ReadDecimal(body, "discount_rate_percentage"),
        AdvancePercentage = reader.ReadDecimal(body, "advance_percentage"),
        ValueDays = reader.ReadInt(body, "value_days"),
        CommissionPercentage = reader.ReadDecimal(body, "commission_percentage"),
        CommissionFixedPerEffect = reader.ReadDecimal(body, "commission_fixed_per_effect"),
        Notes = reader.ReadString(body, "notes"),
    };
}
