// <copyright file="UpsertCustomerDossierCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales.BoundedContext;
using FluentValidation;

namespace FatturaFacile.Application.Sales.BoundedContext.Dossiers;

/// <summary>
/// Validates <see cref="UpsertCustomerDossierCommand"/> with the rules of the Laravel form request.
/// </summary>
public sealed class UpsertCustomerDossierCommandValidator : AbstractValidator<UpsertCustomerDossierCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpsertCustomerDossierCommandValidator"/> class.
    /// </summary>
    public UpsertCustomerDossierCommandValidator()
    {
        this.OptionalText(c => c.CustomerCode.Value, "customer_code", 40);
        this.RequiredText(c => c.CompanyName.Value, "company_name", 180);
        this.OptionalChoice(c => c.HierarchyRole.Value, "hierarchy_role", CustomerHierarchyRoles.Values);
        this.RequiredExactText(c => c.Country.Value, "country", 2);
        this.OptionalExactText(c => c.Currency.Value, "currency", 3);
        this.OptionalText(c => c.UidNumber.Value, "uid_number", 32);
        this.OptionalText(c => c.VatNumber.Value, "vat_number", 32);
        this.OptionalText(c => c.FiscalCode.Value, "fiscal_code", 32);
        this.OptionalText(c => c.SdiCode.Value, "sdi_code", 16);
        this.OptionalEmail(c => c.PecEmail.Value, "pec_email", 180);
        this.OptionalText(c => c.QrIban.Value, "qr_iban", 34);
        this.OptionalNumber(c => c.CreditLimit.Value, "credit_limit", min: 0m, max: null);
        this.OptionalNumber(c => c.CurrentExposure.Value, "current_exposure", min: 0m, max: null);
        this.OptionalNumber(c => c.OverdueBalance.Value, "overdue_balance", min: 0m, max: null);
        this.OptionalChoice(c => c.InsolvencyStatus.Value, "insolvency_status", InsolvencyRiskStatuses.Values);
        this.OptionalInteger(c => c.RiskScore.Value, "risk_score", min: 0, max: 100);
    }
}
