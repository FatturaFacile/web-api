// <copyright file="BlanketAgreementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BlanketAgreements;
using FluentValidation;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// The fields of a blanket agreement request body, read with absent, null or value semantics.
/// </summary>
public sealed class BlanketAgreementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveBlanketAgreementCommand _template;

    private BlanketAgreementPayload(JsonFieldReader reader, SaveBlanketAgreementCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static BlanketAgreementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveBlanketAgreementCommand
        {
            ContactId = reader.ReadGuid(body, "contact_id"),
            AgreementType = reader.ReadString(body, "agreement_type"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate"),
            PricingLockMode = reader.ReadString(body, "pricing_lock_mode"),
            OverReleaseTolerancePercent = reader.ReadDecimal(body, "over_release_tolerance_percent"),
            TotalCommittedAmount = reader.ReadDecimal(body, "total_committed_amount"),
            PaymentTerms = reader.ReadString(body, "payment_terms"),
            Incoterms = reader.ReadString(body, "incoterms"),
            Notes = reader.ReadString(body, "notes"),
            Lines = BlanketAgreementLinePayload.ReadLines(reader, body),
        };
        return new BlanketAgreementPayload(reader, template);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="id">The agreement to update, or <see langword="null"/> to create one.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveBlanketAgreementCommand> EnsureTypesAsync(Guid? id, IValidator<SaveBlanketAgreementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_template with { Id = id }, validator, cancellationToken);
}
