// <copyright file="CreditLimitPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Receivables.Credit;
using FluentValidation;

namespace FatturaFacile.Api.Receivables;

/// <summary>
/// The fields of a credit limit request body, read with absent, null or value semantics.
/// </summary>
public sealed class CreditLimitPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveCreditLimitCommand _template;

    private CreditLimitPayload(JsonFieldReader reader, SaveCreditLimitCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CreditLimitPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveCreditLimitCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            Currency = reader.ReadString(body, "currency"),
            GrantedLimit = reader.ReadDecimal(body, "granted_limit"),
            InsuredLimit = reader.ReadDecimal(body, "insured_limit"),
            InsurerName = reader.ReadString(body, "insurer_name"),
            PolicyNumber = reader.ReadString(body, "policy_number"),
            CoveragePercentage = reader.ReadDecimal(body, "coverage_percentage"),
            MaxOverdueDays = reader.ReadInt(body, "max_overdue_days"),
            OverdueToleranceAmount = reader.ReadDecimal(body, "overdue_tolerance_amount"),
            ReactionPolicy = reader.ReadString(body, "reaction_policy"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new CreditLimitPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The limit to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveCreditLimitCommand> EnsureTypesAsync(Guid? id, IValidator<SaveCreditLimitCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
