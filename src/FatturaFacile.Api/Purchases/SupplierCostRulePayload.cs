// <copyright file="SupplierCostRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.CostRules;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a supplier cost rule request body.
/// </summary>
public sealed class SupplierCostRulePayload
{
    private readonly JsonFieldReader _reader;
    private readonly CreateSupplierCostRuleCommand _template;

    private SupplierCostRulePayload(JsonFieldReader reader, CreateSupplierCostRuleCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SupplierCostRulePayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new CreateSupplierCostRuleCommand(
            reader.ReadGuid(body, "supplier_id").Value,
            reader.ReadString(body, "keyword").Value,
            reader.ReadGuid(body, "cost_account_id").Value);
        return new SupplierCostRulePayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSupplierCostRuleCommand> EnsureTypesAsync(CreateSupplierCostRuleCommand command, IValidator<CreateSupplierCostRuleCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <returns>The command.</returns>
    public CreateSupplierCostRuleCommand ToCommand() => _template;
}
