// <copyright file="QuoteApprovalTierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Cpq;
using FluentValidation;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// Reads the body of the create and update routes of the approval tiers (Laravel "SaveQuoteApprovalTierRequest").
/// </summary>
public static class QuoteApprovalTierPayload
{
    /// <summary>
    /// Reads and validates a body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="id">The tier to update, or null to create.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveQuoteApprovalTierCommand> ReadAsync(JsonElement body, Guid? id, IValidator<SaveQuoteApprovalTierCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(validator);
        var reader = new JsonFieldReader();
        var command = new SaveQuoteApprovalTierCommand(id)
        {
            Level = reader.ReadInt(body, "level"),
            Name = reader.ReadString(body, "name"),
            ApproverRole = reader.ReadString(body, "approver_role"),
            MaxLineDiscountPercent = reader.ReadDecimal(body, "max_line_discount_percent"),
            MaxGlobalDiscountPercent = reader.ReadDecimal(body, "max_global_discount_percent"),
            MinMarginPercent = reader.ReadDecimal(body, "min_margin_percent"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
