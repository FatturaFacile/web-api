// <copyright file="CostAccountPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Purchases.SupplierInvoices;
using FluentValidation;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// The fields of a cost account override request body.
/// </summary>
public sealed class CostAccountPayload
{
    private readonly JsonFieldReader _reader;
    private readonly OverrideCostAccountCommand _template;

    private CostAccountPayload(JsonFieldReader reader, OverrideCostAccountCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CostAccountPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new OverrideCostAccountCommand(
            Guid.Empty,
            reader.ReadGuid(body, "cost_account_id").Value,
            reader.ReadStringList(body, "line_ids").Value);
        return new CostAccountPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<OverrideCostAccountCommand> EnsureTypesAsync(OverrideCostAccountCommand command, IValidator<OverrideCostAccountCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the command.
    /// </summary>
    /// <param name="id">The received document.</param>
    /// <returns>The command.</returns>
    public OverrideCostAccountCommand ToCommand(Guid id) => _template with { Id = id };
}
