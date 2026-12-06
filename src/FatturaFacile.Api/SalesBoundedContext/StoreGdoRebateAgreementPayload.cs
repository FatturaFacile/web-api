// <copyright file="StoreGdoRebateAgreementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.GdoRebates;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/gdo-rebates" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class StoreGdoRebateAgreementPayload
{
    private readonly JsonFieldReader _reader;
    private readonly StoreGdoRebateAgreementCommand _command;

    private StoreGdoRebateAgreementPayload(JsonFieldReader reader, StoreGdoRebateAgreementCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static StoreGdoRebateAgreementPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new StoreGdoRebateAgreementCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            AgreementCode = reader.ReadString(body, "agreement_code"),
            GdoChainName = reader.ReadString(body, "gdo_chain_name"),
            ContractYear = reader.ReadInt(body, "contract_year"),
            Currency = reader.ReadString(body, "currency"),
            TierBrackets = reader.ReadStructure(body, "tier_brackets"),
            SellInVolumeAmount = reader.ReadDecimal(body, "sell_in_volume_amount"),
            SellOutPromoContribution = reader.ReadDecimal(body, "sell_out_promo_contribution"),
            AccruedMonthsCount = reader.ReadInt(body, "accrued_months_count"),
        };
        return new StoreGdoRebateAgreementPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<StoreGdoRebateAgreementCommand> EnsureTypesAsync(IValidator<StoreGdoRebateAgreementCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
