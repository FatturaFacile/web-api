// <copyright file="SwissAnhangPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.SwissAnhang;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the Swiss notes (Anhang) request body (Laravel "updateSwissAnhang"): every field is optional, so only the fields
/// that are sent change, and a field that is sent as null is cleared.
/// </summary>
public sealed class SwissAnhangPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateSwissAnhangCommand _command;

    private SwissAnhangPayload(JsonFieldReader reader, UpdateSwissAnhangCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="fiscalYearId">The fiscal year of the route.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static SwissAnhangPayload Parse(Guid fiscalYearId, JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateSwissAnhangCommand
        {
            FiscalYearId = fiscalYearId,
            FteBand = reader.ReadString(body, "fte_band"),
            ValuationPrinciples = reader.ReadString(body, "valuation_principles"),
            PledgedAssetsAmount = reader.ReadDecimal(body, "pledged_assets_amount"),
            PledgedAssetsDetails = reader.ReadString(body, "pledged_assets_details"),
            LeasingCommitmentsAmount = reader.ReadDecimal(body, "leasing_commitments_amount"),
            LeasingCommitmentsDetails = reader.ReadString(body, "leasing_commitments_details"),
            PensionFundLiabilitiesAmount = reader.ReadDecimal(body, "pension_fund_liabilities_amount"),
            PensionFundLiabilitiesDetails = reader.ReadString(body, "pension_fund_liabilities_details"),
            FireInsuranceValues = reader.ReadStructure(body, "fire_insurance_values"),
            SubsequentEvents = reader.ReadString(body, "subsequent_events"),
            AuditorFeesAudit = reader.ReadDecimal(body, "auditor_fees_audit"),
            AuditorFeesOther = reader.ReadDecimal(body, "auditor_fees_other"),
            ExtraDisclosures = reader.ReadStructure(body, "extra_disclosures"),
        };
        return new SwissAnhangPayload(reader, command);
    }

    /// <summary>
    /// Builds the update command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateSwissAnhangCommand> EnsureTypesAsync(IValidator<UpdateSwissAnhangCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
