// <copyright file="CalculateFranchisingRoyaltyPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.FranchisingAffiliates;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/franchising-affiliates" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class CalculateFranchisingRoyaltyPayload
{
    private readonly JsonFieldReader _reader;
    private readonly CalculateFranchisingRoyaltyCommand _command;

    private CalculateFranchisingRoyaltyPayload(JsonFieldReader reader, CalculateFranchisingRoyaltyCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static CalculateFranchisingRoyaltyPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new CalculateFranchisingRoyaltyCommand
        {
            DossierId = reader.ReadGuid(body, "dossier_id"),
            AffiliateCode = reader.ReadString(body, "affiliate_code"),
            FranchisorBrand = reader.ReadString(body, "franchisor_brand"),
            StoreName = reader.ReadString(body, "store_name"),
            Country = reader.ReadString(body, "country"),
            Currency = reader.ReadString(body, "currency"),
            SellOutTurnover = reader.ReadDecimal(body, "sell_out_turnover"),
            RoyaltyRatePct = reader.ReadDecimal(body, "royalty_rate_pct"),
            MarketingFundRatePct = reader.ReadDecimal(body, "marketing_fund_rate_pct"),
            PushedPriceListVersion = reader.ReadString(body, "pushed_price_list_version"),
            NetworkAvgTurnover = reader.ReadDecimal(body, "network_avg_turnover"),
        };
        return new CalculateFranchisingRoyaltyPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<CalculateFranchisingRoyaltyCommand> EnsureTypesAsync(IValidator<CalculateFranchisingRoyaltyCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
