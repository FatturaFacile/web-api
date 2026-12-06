// <copyright file="VatTaxSettingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Ledger.TaxSettings;
using FluentValidation;

namespace FatturaFacile.Api.Ledger;

/// <summary>
/// The fields of the VAT settings request body (Laravel "UpdateVatTaxSettingRequest").
/// </summary>
public sealed class VatTaxSettingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpdateVatTaxSettingCommand _command;

    private VatTaxSettingPayload(JsonFieldReader reader, UpdateVatTaxSettingCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static VatTaxSettingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateVatTaxSettingCommand
        {
            Periodicity = reader.ReadString(body, "periodicity"),
            Regime = reader.ReadString(body, "regime"),
            SssRate1 = reader.ReadDecimal(body, "sss_rate_1"),
            SssRate2 = reader.ReadDecimal(body, "sss_rate_2"),
            FlatTaxRates = reader.ReadStructure(body, "flat_tax_rates"),
            FlatRateAdjustmentAccountId = reader.ReadGuid(body, "flat_rate_adjustment_account_id"),
            AcquisitionTaxAccountId = reader.ReadGuid(body, "acquisition_tax_account_id"),
            OutputVatAccountIds = reader.ReadStringList(body, "output_vat_account_ids"),
            InputVatAccountIds = reader.ReadStringList(body, "input_vat_account_ids"),
            SettlementAccountId = reader.ReadGuid(body, "settlement_account_id"),
            InterestExpenseAccountId = reader.ReadGuid(body, "interest_expense_account_id"),
            DeclarantTaxCode = reader.ReadString(body, "declarant_tax_code"),
            DeclarantRoleCode = reader.ReadString(body, "declarant_role_code"),
            CarryOverBelowMinimum = reader.ReadBoolean(body, "carry_over_below_minimum"),
            MwstBasis = reader.ReadString(body, "mwst_basis"),
            LipeProrataPercent = reader.ReadDecimal(body, "lipe_prorata_percent"),
            LipeAdvanceAmount = reader.ReadDecimal(body, "lipe_advance_amount"),
        };
        return new VatTaxSettingPayload(reader, command);
    }

    /// <summary>
    /// Builds the update command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpdateVatTaxSettingCommand> EnsureTypesAsync(IValidator<UpdateVatTaxSettingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
