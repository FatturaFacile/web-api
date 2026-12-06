// <copyright file="SupplierContractPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Procurement.SupplierContracts;
using FluentValidation;

namespace FatturaFacile.Api.Procurement;

/// <summary>
/// The body of the registration and of the update of a supplier contract: supplier_id, contract_number, title, contract_type,
/// status, starts_at, ends_at, total_committed_amount, consumed_amount, minimum_spend_amount, alert_threshold_percent,
/// currency, payment_terms_code and incoterms.
/// </summary>
public sealed class SupplierContractPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SupplierContractInput _input;

    private SupplierContractPayload(JsonFieldReader reader, SupplierContractInput input)
    {
        _reader = reader;
        _input = input;
    }

    /// <summary>
    /// Reads the body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload.</returns>
    public static SupplierContractPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var input = new SupplierContractInput
        {
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            Title = reader.ReadString(body, "title"),
            ContractType = reader.ReadString(body, "contract_type"),
            Status = reader.ReadString(body, "status"),
            StartsAt = reader.ReadDateOnly(body, "starts_at"),
            EndsAt = reader.ReadDateOnly(body, "ends_at"),
            TotalCommittedAmount = reader.ReadDecimal(body, "total_committed_amount"),
            ConsumedAmount = reader.ReadDecimal(body, "consumed_amount"),
            MinimumSpendAmount = reader.ReadDecimal(body, "minimum_spend_amount"),
            AlertThresholdPercent = reader.ReadDecimal(body, "alert_threshold_percent"),
            Currency = reader.ReadString(body, "currency"),
            PaymentTermsCode = reader.ReadString(body, "payment_terms_code"),
            Incoterms = reader.ReadString(body, "incoterms"),
        };
        return new SupplierContractPayload(reader, input);
    }

    /// <summary>
    /// Builds the registration command once the types and the rules are checked.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CreateSupplierContractCommand> EnsureCreateAsync(IValidator<CreateSupplierContractCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new CreateSupplierContractCommand(_input), validator, cancellationToken);

    /// <summary>
    /// Builds the update command once the types and the rules are checked.
    /// </summary>
    /// <param name="id">The contract of the route.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSupplierContractCommand> EnsureUpdateAsync(Guid id, IValidator<UpdateSupplierContractCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(new UpdateSupplierContractCommand(id, _input), validator, cancellationToken);
}
