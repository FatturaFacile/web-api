// <copyright file="StorePublicPrivateTenderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Tenders;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/tenders" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class StorePublicPrivateTenderPayload
{
    private readonly JsonFieldReader _reader;
    private readonly StorePublicPrivateTenderCommand _command;

    private StorePublicPrivateTenderPayload(JsonFieldReader reader, StorePublicPrivateTenderCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StorePublicPrivateTenderPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new StorePublicPrivateTenderCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            TenderCode = reader.ReadString(body, "tender_code"),
            Title = reader.ReadString(body, "title"),
            ProcurementFramework = reader.ReadString(body, "procurement_framework"),
            ContractingAuthority = reader.ReadString(body, "contracting_authority"),
            CigCode = reader.ReadString(body, "cig_code"),
            CupCode = reader.ReadString(body, "cup_code"),
            SoaCategory = reader.ReadString(body, "soa_category"),
            EdgueStatus = reader.ReadString(body, "edgue_status"),
            FvoePassoeRef = reader.ReadString(body, "fvoe_passoe_ref"),
            QualificationVault = reader.ReadStructure(body, "qualification_vault"),
            AdminEnvelopeStatus = reader.ReadString(body, "admin_envelope_status"),
            TechnicalEnvelopeScore = reader.ReadDecimal(body, "technical_envelope_score"),
            EconomicEnvelopeScore = reader.ReadDecimal(body, "economic_envelope_score"),
            BidAmount = reader.ReadDecimal(body, "bid_amount"),
            Currency = reader.ReadString(body, "currency"),
            PipelineStage = reader.ReadString(body, "pipeline_stage"),
        };
        return new StorePublicPrivateTenderPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<StorePublicPrivateTenderCommand> EnsureTypesAsync(IValidator<StorePublicPrivateTenderCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
