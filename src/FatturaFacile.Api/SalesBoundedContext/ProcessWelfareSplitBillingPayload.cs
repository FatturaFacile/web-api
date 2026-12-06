// <copyright file="ProcessWelfareSplitBillingPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.WelfareConventions;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/welfare-conventions" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class ProcessWelfareSplitBillingPayload
{
    private readonly JsonFieldReader _reader;
    private readonly ProcessWelfareSplitBillingCommand _command;

    private ProcessWelfareSplitBillingPayload(JsonFieldReader reader, ProcessWelfareSplitBillingCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ProcessWelfareSplitBillingPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new ProcessWelfareSplitBillingCommand
        {
            PartnerDossierId = reader.ReadGuid(body, "partner_dossier_id"),
            ConventionCode = reader.ReadString(body, "convention_code"),
            PartnerCompanyName = reader.ReadString(body, "partner_company_name"),
            CorporateEmailDomain = reader.ReadString(body, "corporate_email_domain"),
            EmployeeEmail = reader.ReadString(body, "employee_email"),
            CralBadgeNumber = reader.ReadString(body, "cral_badge_number"),
            WelfareRegime = reader.ReadString(body, "welfare_regime"),
            VoucherProvider = reader.ReadString(body, "voucher_provider"),
            GrossBasketAmount = reader.ReadDecimal(body, "gross_basket_amount"),
            ConventionDiscountPct = reader.ReadDecimal(body, "convention_discount_pct"),
            EmployerWelfareSplitPct = reader.ReadDecimal(body, "employer_welfare_split_pct"),
            RegimeAnnualLimit = reader.ReadDecimal(body, "regime_annual_limit"),
            Currency = reader.ReadString(body, "currency"),
        };
        return new ProcessWelfareSplitBillingPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<ProcessWelfareSplitBillingCommand> EnsureTypesAsync(IValidator<ProcessWelfareSplitBillingCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
