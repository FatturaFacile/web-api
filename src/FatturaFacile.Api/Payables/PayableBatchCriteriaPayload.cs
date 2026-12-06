// <copyright file="PayableBatchCriteriaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Payables;
using FluentValidation;

namespace FatturaFacile.Api.Payables;

/// <summary>
/// The body of the batch preview and creation endpoints: cutoff_date, prioritize_skonto, currency, supplier_id, item_ids and
/// set_off_ids.
/// </summary>
public sealed class PayableBatchCriteriaPayload
{
    private readonly JsonFieldReader _reader;
    private readonly PayableBatchCriteriaInput _criteria;

    private PayableBatchCriteriaPayload(JsonFieldReader reader, PayableBatchCriteriaInput criteria)
    {
        _reader = reader;
        _criteria = criteria;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static PayableBatchCriteriaPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var criteria = new PayableBatchCriteriaInput
        {
            CutoffDate = reader.ReadString(body, "cutoff_date"),
            PrioritizeSkonto = reader.ReadBoolean(body, "prioritize_skonto"),
            Currency = reader.ReadString(body, "currency"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            ItemIds = reader.ReadStringList(body, "item_ids"),
            SetOffIds = reader.ReadStringList(body, "set_off_ids"),
        };
        return new PayableBatchCriteriaPayload(reader, criteria);
    }

    /// <summary>
    /// Builds the preview query once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public Task<PreviewPayableBatchQuery> EnsurePreviewAsync(IValidator<PreviewPayableBatchQuery> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new PreviewPayableBatchQuery(_criteria), validator, cancellationToken);

    /// <summary>
    /// Builds the creation command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreatePayableBatchCommand> EnsureCreateAsync(IValidator<CreatePayableBatchCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreatePayableBatchCommand(_criteria), validator, cancellationToken);
}
