// <copyright file="CustomerDossierBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Builds a customer dossier (Laravel "UpsertCustomer360DossierHandler"): verifies and normalizes the fiscal identity, derives the
/// insolvency status and the risk score from the credit position when they are not sent, and computes the 360 summary.
/// </summary>
public sealed class CustomerDossierBuilder : ISbcRecordBuilder<UpsertCustomerDossierCommand, SbcCustomerDossier>
{
    private const string EuroCode = "EUR";
    private const string FrancCode = "CHF";
    private const decimal Hundred = 100m;

    /// <inheritdoc/>
    public Task<SbcCustomerDossier> BuildAsync(UpsertCustomerDossierCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        var fiscal = FiscalIdentity.Create(
            command.Country.Value,
            command.UidNumber.Value,
            command.VatNumber.Value,
            command.FiscalCode.Value,
            command.SdiCode.Value,
            command.PecEmail.Value,
            command.QrIban.Value);
        var creditLimit = Money(command.CreditLimit.Value);
        var exposure = Money(command.CurrentExposure.Value);
        var overdue = Money(command.OverdueBalance.Value);
        var insolvency = command.InsolvencyStatus.Value ?? DeriveInsolvency(creditLimit, exposure, overdue);
        var dossier = new SbcCustomerDossier
        {
            ParentDossierId = command.ParentDossierId.Value,
            ContactId = command.ContactId.Value,
            CustomerCode = command.CustomerCode.Value ?? SbcCodes.Next("CUST-", 6),
            CompanyName = command.CompanyName.Value!,
            HierarchyRole = command.HierarchyRole.Value ?? CustomerHierarchyRoles.Subsidiary,
            Country = fiscal.Country,
            Currency = command.Currency.Value ?? (string.Equals(fiscal.Country, FiscalIdentifiers.Italy, StringComparison.Ordinal) ? EuroCode : FrancCode),
            UidNumber = fiscal.UidNumber,
            VatNumber = fiscal.VatNumber,
            FiscalCode = fiscal.FiscalCode,
            SdiCode = fiscal.SdiCode,
            PecEmail = fiscal.PecEmail,
            QrIban = fiscal.QrIban,
            Addresses = SbcJson.Raw(command.Addresses.Value) ?? "[]",
            Contacts = SbcJson.Raw(command.Contacts.Value) ?? "[]",
            CreditLimit = creditLimit,
            CurrentExposure = exposure,
            OverdueBalance = overdue,
            InsolvencyStatus = insolvency,
            RiskScore = command.RiskScore.Value ?? RiskOf(insolvency),
            Summary360 = SbcJson.Write(Summary(creditLimit, exposure, fiscal)),
        };
        return Task.FromResult(dossier);
    }

    private static decimal Money(decimal? amount) => SbcMoney.ToCents(SbcMoney.Normalize(amount ?? 0m));

    private static string DeriveInsolvency(decimal creditLimit, decimal exposure, decimal overdue)
    {
        var worsened = exposure > creditLimit ? InsolvencyRiskStatuses.CreditHold : InsolvencyRiskStatuses.Watchlist;
        return overdue <= 0m ? InsolvencyRiskStatuses.Performing : worsened;
    }

    private static int RiskOf(string insolvency) => insolvency switch
    {
        InsolvencyRiskStatuses.InsolventLegal => 95,
        InsolvencyRiskStatuses.CreditHold => 75,
        InsolvencyRiskStatuses.Watchlist => 45,
        _ => 15,
    };

    private static JsonObject Summary(decimal creditLimit, decimal exposure, FiscalIdentity fiscal) => new()
    {
        ["available_credit"] = Math.Max(0m, creditLimit - exposure),
        ["utilization_pct"] = creditLimit > 0m ? SbcMoney.Round(exposure / creditLimit * Hundred, 2) : 0m,
        ["fiscal_verified"] = fiscal.UidNumber is not null || fiscal.VatNumber is not null,
    };
}
