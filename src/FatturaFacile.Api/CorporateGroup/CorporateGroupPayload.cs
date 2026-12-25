// <copyright file="CorporateGroupPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.CorporateGroup;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Platform.Companies;
using FluentValidation;

namespace FatturaFacile.Api.CorporateGroup;

/// <summary>Reads the bodies of the corporate group requests.</summary>
/// <remarks>The screens send "name" for the legal name: it is read when "legal_name" is not sent.</remarks>
public static class CorporateGroupPayload
{
    /// <summary>Reads a new company; only the owner and the administrators may create it.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCompanyCommand> CompanyAsync(JsonElement body, IValidator<CreateCompanyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCompanyCommand
        {
            Code = reader.ReadString(body, "code").Value ?? string.Empty,
            LegalName = LegalName(reader, body).Value ?? string.Empty,
            TradeName = reader.ReadString(body, "trade_name").Value,
            VatNumber = reader.ReadString(body, "vat_number").Value,
            TaxCode = reader.ReadString(body, "tax_code").Value,
            Country = reader.ReadString(body, "country").Value ?? "IT",
            Currency = reader.ReadString(body, "currency").Value ?? "EUR",
            ParentCompanyId = reader.ReadGuid(body, "parent_company_id").Value,
            ConsolidationMethod = reader.ReadString(body, "consolidation_method").Value,
            OwnershipPercentage = reader.ReadDecimal(body, "ownership_percentage").Value,
            SharesMasterData = reader.ReadBoolean(body, "shares_master_data").Value,
            AdministratorsOnly = true,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the changes of a company.</summary>
    /// <param name="id">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateGroupCompanyCommand> CompanyChangesAsync(
        Guid id,
        JsonElement body,
        IValidator<UpdateGroupCompanyCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateGroupCompanyCommand
        {
            Id = id,
            LegalName = LegalName(reader, body),
            TradeName = reader.ReadString(body, "trade_name"),
            VatNumber = reader.ReadString(body, "vat_number"),
            TaxCode = reader.ReadString(body, "tax_code"),
            ParentCompanyId = reader.ReadGuid(body, "parent_company_id"),
            ConsolidationMethod = reader.ReadString(body, "consolidation_method"),
            OwnershipPercentage = reader.ReadDecimal(body, "ownership_percentage"),
            SharesMasterData = reader.ReadBoolean(body, "shares_master_data"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new site.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCompanySiteCommand> SiteAsync(
        Guid companyId,
        JsonElement body,
        IValidator<CreateCompanySiteCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCompanySiteCommand
        {
            CompanyId = companyId,
            Code = reader.ReadString(body, "code").Value ?? string.Empty,
            Name = reader.ReadString(body, "name").Value ?? string.Empty,
            SiteType = reader.ReadString(body, "site_type").Value,
            AddressLine = reader.ReadString(body, "address_line").Value,
            City = reader.ReadString(body, "city").Value,
            PostalCode = reader.ReadString(body, "postal_code").Value,
            Province = reader.ReadString(body, "province").Value,
            Country = reader.ReadString(body, "country").Value,
            CostCenterId = reader.ReadGuid(body, "cost_center_id").Value,
            ProfitCenterId = reader.ReadGuid(body, "profit_center_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a company membership.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCompanyMemberCommand> MemberAsync(
        Guid companyId,
        JsonElement body,
        IValidator<SaveCompanyMemberCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCompanyMemberCommand
        {
            CompanyId = companyId,
            UserId = reader.ReadGuid(body, "user_id").Value,
            Role = reader.ReadString(body, "role").Value,
            Permissions = reader.ReadStringList(body, "permissions").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the intercompany accounts.</summary>
    /// <param name="companyId">The company.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateAccountingSettingsCommand> AccountingSettingsAsync(
        Guid companyId,
        JsonElement body,
        IValidator<UpdateAccountingSettingsCommand> validator,
        CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateAccountingSettingsCommand
        {
            CompanyId = companyId,
            IcReceivableAccountId = reader.ReadGuid(body, "ic_receivable_account_id"),
            IcPayableAccountId = reader.ReadGuid(body, "ic_payable_account_id"),
            IcRevenueAccountId = reader.ReadGuid(body, "ic_revenue_account_id"),
            IcExpenseAccountId = reader.ReadGuid(body, "ic_expense_account_id"),
            VatPayableAccountId = reader.ReadGuid(body, "vat_payable_account_id"),
            VatReceivableAccountId = reader.ReadGuid(body, "vat_receivable_account_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<string?> LegalName(JsonFieldReader reader, JsonElement body)
    {
        var legal = reader.ReadString(body, "legal_name");
        return legal.HasValue ? legal : reader.ReadString(body, "name", "legal_name");
    }
}
