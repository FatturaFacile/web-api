// <copyright file="RegistryCatalogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The catalogs of the registry and of the fees.</summary>
public static class RegistryCatalogs
{
    /// <summary>Gets the definitions.</summary>
    public static IReadOnlyList<ICatalogDefinition> All { get; } =
    [
        new CatalogDefinition<AssociationRegistryType>
        {
            Name = "registry-types",
            Fields =
            [
                CatalogFields.Code((AssociationRegistryType x) => x.Code),
                CatalogFields.Name((AssociationRegistryType x) => x.Name),
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationRegistryType x) => x.Kind) with { MaxLength = 30, Allowed = ["member", "cardholder", "candidate", "volunteer", "sponsor", "instructor", "donor", "supplier_link", "custom"] },
                CatalogFields.Of("description", CatalogFieldKind.Text, (AssociationRegistryType x) => x.Description) with { MaxLength = 2000, Nullable = true },
                CatalogFields.Flag("is_active", (AssociationRegistryType x) => x.IsActive),
                CatalogFields.Order((AssociationRegistryType x) => x.SortOrder),
            ],
        },
        new CatalogDefinition<AssociationSocialRole>
        {
            Name = "social-roles",
            Fields =
            [
                CatalogFields.Code((AssociationSocialRole x) => x.Code),
                CatalogFields.Name((AssociationSocialRole x) => x.Name),
                CatalogFields.Flag("is_single_holder", (AssociationSocialRole x) => x.IsSingleHolder),
                CatalogFields.Flag("is_active", (AssociationSocialRole x) => x.IsActive),
                CatalogFields.Order((AssociationSocialRole x) => x.SortOrder),
            ],
        },
        new CatalogDefinition<AssociationCustomField>
        {
            Name = "custom-fields",
            Fields =
            [
                CatalogFields.Code((AssociationCustomField x) => x.Code),
                CatalogFields.Of("label", CatalogFieldKind.Text, (AssociationCustomField x) => x.Label) with { Required = true, MaxLength = 255 },
                CatalogFields.Of("type", CatalogFieldKind.Text, (AssociationCustomField x) => x.Type) with { MaxLength = 20, Allowed = ["text", "number", "date", "boolean", "select"] },
                CatalogFields.Of("options", CatalogFieldKind.TextList, (AssociationCustomField x) => x.OptionsJson) with { Nullable = true, MaxLength = 255 },
                CatalogFields.Flag("is_required", (AssociationCustomField x) => x.IsRequired),
                CatalogFields.Flag("is_active", (AssociationCustomField x) => x.IsActive),
                CatalogFields.Order((AssociationCustomField x) => x.SortOrder),
            ],
        },
        new CatalogDefinition<AssociationFamily>
        {
            Name = "families",
            Fields =
            [
                CatalogFields.Name((AssociationFamily x) => x.Name),
            ],
        },
        new CatalogDefinition<AssociationYear>
        {
            Name = "years",
            Fields =
            [
                CatalogFields.Code((AssociationYear x) => x.Code, 30),
                CatalogFields.Name((AssociationYear x) => x.Name),
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationYear x) => x.Kind) with { MaxLength = 20, Allowed = ["associative", "sport"] },
                CatalogFields.Of("starts_on", CatalogFieldKind.Date, (AssociationYear x) => x.StartsOn) with { Required = true },
                CatalogFields.Of("ends_on", CatalogFieldKind.Date, (AssociationYear x) => x.EndsOn) with { Required = true, NotBefore = "starts_on" },
                CatalogFields.Of("status", CatalogFieldKind.Text, (AssociationYear x) => x.Status) with { MaxLength = 20, Allowed = ["open", "closed"] },
            ],
        },
        new CatalogDefinition<AssociationMembershipType>
        {
            Name = "membership-types",
            Fields =
            [
                CatalogFields.Code((AssociationMembershipType x) => x.Code),
                CatalogFields.Name((AssociationMembershipType x) => x.Name),
                CatalogFields.Of("registry_type_id", CatalogFieldKind.Reference, (AssociationMembershipType x) => x.RegistryTypeId) with { Reference = CatalogReference.RegistryType, Nullable = true },
                CatalogFields.Of("fee_plan_id", CatalogFieldKind.Reference, (AssociationMembershipType x) => x.FeePlanId) with { Reference = CatalogReference.FeePlan, Nullable = true },
                CatalogFields.Flag("requires_board_decision", (AssociationMembershipType x) => x.RequiresBoardDecision),
                CatalogFields.Flag("has_voting_rights", (AssociationMembershipType x) => x.HasVotingRights),
                CatalogFields.Flag("is_active", (AssociationMembershipType x) => x.IsActive),
                CatalogFields.Of("description", CatalogFieldKind.Text, (AssociationMembershipType x) => x.Description) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationFeePlan>
        {
            Name = "fee-plans",
            Fields =
            [
                CatalogFields.Code((AssociationFeePlan x) => x.Code),
                CatalogFields.Name((AssociationFeePlan x) => x.Name),
                CatalogFields.Of("frequency", CatalogFieldKind.Text, (AssociationFeePlan x) => x.Frequency) with { MaxLength = 20, Required = true, Allowed = ["one_off", "monthly", "bimonthly", "quarterly", "four_monthly", "half_yearly", "annual", "per_attendance"] },
                CatalogFields.Of("amount", CatalogFieldKind.Fraction, (AssociationFeePlan x) => x.Amount) with { Pattern = CatalogFields.AmountPattern, Required = true },
                CatalogFields.Of("lessons_included", CatalogFieldKind.WholeNumber, (AssociationFeePlan x) => x.LessonsIncluded) with { Nullable = true, Min = 1, Max = 10000 },
                CatalogFields.Of("instalments", CatalogFieldKind.WholeNumber, (AssociationFeePlan x) => x.Instalments) with { Nullable = true, Min = 2, Max = 60 },
                CatalogFields.Of("tax_rate", CatalogFieldKind.Fraction, (AssociationFeePlan x) => x.TaxRate) with { Min = 0, Max = 100 },
                CatalogFields.Of("revenue_account_id", CatalogFieldKind.Reference, (AssociationFeePlan x) => x.RevenueAccountId) with { Reference = CatalogReference.LedgerAccount, Nullable = true },
                CatalogFields.Flag("is_active", (AssociationFeePlan x) => x.IsActive),
            ],
        },
        new CatalogDefinition<AssociationFamilyDiscount>
        {
            Name = "family-discounts",
            Fields =
            [
                CatalogFields.Name((AssociationFamilyDiscount x) => x.Name),
                CatalogFields.Of("from_position", CatalogFieldKind.WholeNumber, (AssociationFamilyDiscount x) => x.FromPosition) with { Required = true, Min = 2, Max = 100 },
                CatalogFields.Of("percentage", CatalogFieldKind.Fraction, (AssociationFamilyDiscount x) => x.Percentage) with { Required = true, Min = 0, Max = 100, AboveMin = true },
                CatalogFields.Flag("is_active", (AssociationFamilyDiscount x) => x.IsActive),
            ],
        },
        new CatalogDefinition<AssociationDiscipline>
        {
            Name = "disciplines",
            Fields =
            [
                CatalogFields.Code((AssociationDiscipline x) => x.Code),
                CatalogFields.Name((AssociationDiscipline x) => x.Name),
                CatalogFields.Flag("is_active", (AssociationDiscipline x) => x.IsActive),
            ],
        },
        new CatalogDefinition<AssociationDepartment>
        {
            Name = "departments",
            Fields =
            [
                CatalogFields.Name((AssociationDepartment x) => x.Name),
                CatalogFields.Flag("is_active", (AssociationDepartment x) => x.IsActive),
            ],
        },
    ];
}
