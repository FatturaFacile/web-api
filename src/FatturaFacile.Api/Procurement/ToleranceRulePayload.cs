// <copyright file="ToleranceRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.InvoiceMatching;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of a matching tolerance rule: name, scope, supplier_id, item_category, match_type, priority, the price and quantity
/// tolerances, currency, is_active and notes.
/// </summary>
public sealed class ToleranceRulePayload
{
    private readonly JsonFieldReader _reader;
    private readonly ToleranceRuleInput _input;

    private ToleranceRulePayload(JsonFieldReader reader, ToleranceRuleInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static ToleranceRulePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new ToleranceRuleInput
        {
            Name = reader.ReadString(body, "name").Value,
            Scope = reader.ReadString(body, "scope").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            ItemCategory = reader.ReadString(body, "item_category").Value,
            MatchType = reader.ReadString(body, "match_type").Value,
            Priority = reader.ReadInt(body, "priority").Value,
            PriceTolerancePercent = reader.ReadDecimal(body, "price_tolerance_percent").Value,
            PriceToleranceAmount = reader.ReadDecimal(body, "price_tolerance_amount").Value,
            QuantityTolerancePercent = reader.ReadDecimal(body, "quantity_tolerance_percent").Value,
            QuantityToleranceAmount = reader.ReadDecimal(body, "quantity_tolerance_amount").Value,
            Currency = reader.ReadString(body, "currency").Value,
            IsActive = reader.ReadBoolean(body, "is_active").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return new ToleranceRulePayload(reader, input);
    }

    /// <summary>
    /// Builds the create command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateToleranceRuleCommand> EnsureCreateAsync(IValidator<CreateToleranceRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateToleranceRuleCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The rule of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateToleranceRuleCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateToleranceRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateToleranceRuleCommand(id, _input), validator, cancellationToken);
}
