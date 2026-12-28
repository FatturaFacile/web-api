// <copyright file="FinanceCatalogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The catalogs of fundraising, third sector, sport work and sections.</summary>
public static class FinanceCatalogs
{
    /// <summary>Gets the definitions.</summary>
    public static IReadOnlyList<ICatalogDefinition> All { get; } =
    [
        new CatalogDefinition<AssociationDonor>
        {
            Name = "donors",
            Fields =
            [
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationDonor x) => x.Kind) with { MaxLength = 20, Allowed = ["person", "organization"] },
                CatalogFields.Of("member_id", CatalogFieldKind.Reference, (AssociationDonor x) => x.MemberId) with { Reference = CatalogReference.Member, Nullable = true },
                CatalogFields.Of("contact_id", CatalogFieldKind.Reference, (AssociationDonor x) => x.ContactId) with { Reference = CatalogReference.Contact, Nullable = true },
                CatalogFields.Of("name", CatalogFieldKind.Secret, (AssociationDonor x) => x.NameProtected) with { RequiredOnCreate = true, MaxLength = 255 },
                CatalogFields.Of("tax_code", CatalogFieldKind.Secret, (AssociationDonor x) => x.TaxCodeProtected) with { Nullable = true, MaxLength = 32 },
                CatalogFields.Of("email", CatalogFieldKind.Secret, (AssociationDonor x) => x.EmailProtected) with { Nullable = true, MaxLength = 255, Pattern = @"^[^@\s]+@[^@\s]+$" },
                CatalogFields.Of("address", CatalogFieldKind.Secret, (AssociationDonor x) => x.AddressProtected) with { Nullable = true, MaxLength = 500 },
                CatalogFields.Of("notes", CatalogFieldKind.Secret, (AssociationDonor x) => x.NotesProtected) with { Nullable = true, MaxLength = 2000 },
            ],
            Prepare = (entry, tenantId, support) => entry.TaxCodeHash = entry.TaxCodeProtected is null
                ? null
                : AssociationBlindIndex.TaxCode(support.Protector.Unprotect(entry.TaxCodeProtected), tenantId, support.Options.Value.CredentialSecret),
        },
        new CatalogDefinition<AssociationSponsor>
        {
            Name = "sponsors",
            Fields =
            [
                CatalogFields.Name((AssociationSponsor x) => x.Name),
                CatalogFields.Of("contact_id", CatalogFieldKind.Reference, (AssociationSponsor x) => x.ContactId) with { Reference = CatalogReference.Contact, Nullable = true },
                CatalogFields.Of("vat_number", CatalogFieldKind.Text, (AssociationSponsor x) => x.VatNumber) with { MaxLength = 30, Nullable = true },
                CatalogFields.Of("email", CatalogFieldKind.Text, (AssociationSponsor x) => x.Email) with { MaxLength = 255, Nullable = true, Pattern = @"^[^@\s]+@[^@\s]+$" },
                CatalogFields.Of("notes", CatalogFieldKind.Text, (AssociationSponsor x) => x.Notes) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationSponsorContract>
        {
            Name = "sponsor-contracts",
            Fields =
            [
                CatalogFields.Of("sponsor_id", CatalogFieldKind.Reference, (AssociationSponsorContract x) => x.SponsorId) with { Reference = CatalogReference.Sponsor, RequiredOnCreate = true },
                CatalogFields.Of("title", CatalogFieldKind.Text, (AssociationSponsorContract x) => x.Title) with { MaxLength = 255, RequiredOnCreate = true },
                CatalogFields.Of("starts_on", CatalogFieldKind.Date, (AssociationSponsorContract x) => x.StartsOn) with { RequiredOnCreate = true },
                CatalogFields.Of("ends_on", CatalogFieldKind.Date, (AssociationSponsorContract x) => x.EndsOn) with { Nullable = true, NotBefore = "starts_on" },
                CatalogFields.Of("amount", CatalogFieldKind.Fraction, (AssociationSponsorContract x) => x.Amount) with { Pattern = CatalogFields.AmountPattern, RequiredOnCreate = true },
                CatalogFields.Of("consideration", CatalogFieldKind.Text, (AssociationSponsorContract x) => x.Consideration) with { MaxLength = 5000, Nullable = true },
                CatalogFields.Of("status", CatalogFieldKind.Text, (AssociationSponsorContract x) => x.Status) with { MaxLength = 20, Allowed = ["draft", "active", "ended"] },
                CatalogFields.Of("campaign_id", CatalogFieldKind.Reference, (AssociationSponsorContract x) => x.CampaignId) with { Reference = CatalogReference.Campaign, Nullable = true },
                CatalogFields.Of("invoice_id", CatalogFieldKind.Reference, (AssociationSponsorContract x) => x.InvoiceId) with { Reference = CatalogReference.Invoice, Nullable = true },
            ],
            Extend = (entry, values) => values["original_name"] = entry.OriginalName,
        },
        new CatalogDefinition<AssociationExpenseCategory>
        {
            Name = "expense-categories",
            Fields =
            [
                CatalogFields.Of("scope", CatalogFieldKind.Text, (AssociationExpenseCategory x) => x.Scope) with { MaxLength = 30, RequiredOnCreate = true, Allowed = ["five_per_mille", "campaign"] },
                CatalogFields.Of("code", CatalogFieldKind.Text, (AssociationExpenseCategory x) => x.Code) with { MaxLength = 50, RequiredOnCreate = true, Pattern = CatalogFields.CodePattern },
                CatalogFields.Name((AssociationExpenseCategory x) => x.Name),
                CatalogFields.Order((AssociationExpenseCategory x) => x.SortOrder),
            ],
        },
        new CatalogDefinition<AssociationGeneralInterestActivity>
        {
            Name = "general-interest-activities",
            Fields =
            [
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationGeneralInterestActivity x) => x.Kind) with { MaxLength = 20, Allowed = ["general_interest", "secondary"] },
                CatalogFields.Of("reference", CatalogFieldKind.Text, (AssociationGeneralInterestActivity x) => x.Reference) with { MaxLength = 20, RequiredOnCreate = true },
                CatalogFields.Of("description", CatalogFieldKind.Text, (AssociationGeneralInterestActivity x) => x.Description) with { MaxLength = 1000, RequiredOnCreate = true },
                CatalogFields.Of("statute_clause", CatalogFieldKind.Text, (AssociationGeneralInterestActivity x) => x.StatuteClause) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("cost_center_id", CatalogFieldKind.Reference, (AssociationGeneralInterestActivity x) => x.CostCenterId) with { Reference = CatalogReference.CostCenter, Nullable = true },
                CatalogFields.Flag("is_active", (AssociationGeneralInterestActivity x) => x.IsActive),
            ],
        },
        new CatalogDefinition<AssociationSportCollaborator>
        {
            Name = "sport-collaborators",
            Fields =
            [
                CatalogFields.Of("member_id", CatalogFieldKind.Reference, (AssociationSportCollaborator x) => x.MemberId) with { Reference = CatalogReference.Member, RequiredOnCreate = true },
                CatalogFields.Of("role", CatalogFieldKind.Text, (AssociationSportCollaborator x) => x.Role) with { MaxLength = 100, RequiredOnCreate = true },
                CatalogFields.Of("qualification", CatalogFieldKind.Text, (AssociationSportCollaborator x) => x.Qualification) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("discipline_id", CatalogFieldKind.Reference, (AssociationSportCollaborator x) => x.DisciplineId) with { Reference = CatalogReference.Discipline, Nullable = true },
                CatalogFields.Of("starts_on", CatalogFieldKind.Date, (AssociationSportCollaborator x) => x.StartsOn) with { RequiredOnCreate = true },
                CatalogFields.Of("ends_on", CatalogFieldKind.Date, (AssociationSportCollaborator x) => x.EndsOn) with { Nullable = true, NotBefore = "starts_on" },
                CatalogFields.Of("insurer", CatalogFieldKind.Text, (AssociationSportCollaborator x) => x.Insurer) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("insurance_policy", CatalogFieldKind.Text, (AssociationSportCollaborator x) => x.InsurancePolicy) with { MaxLength = 100, Nullable = true },
                CatalogFields.Of("insurance_expires_on", CatalogFieldKind.Date, (AssociationSportCollaborator x) => x.InsuranceExpiresOn) with { Nullable = true },
                CatalogFields.Of("notes", CatalogFieldKind.Text, (AssociationSportCollaborator x) => x.Notes) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationSportContract>
        {
            Name = "sport-contracts",
            Fields =
            [
                CatalogFields.Of("collaborator_id", CatalogFieldKind.Reference, (AssociationSportContract x) => x.CollaboratorId) with { Reference = CatalogReference.SportCollaborator, RequiredOnCreate = true },
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationSportContract x) => x.Kind) with { MaxLength = 60, RequiredOnCreate = true },
                CatalogFields.Of("starts_on", CatalogFieldKind.Date, (AssociationSportContract x) => x.StartsOn) with { RequiredOnCreate = true },
                CatalogFields.Of("ends_on", CatalogFieldKind.Date, (AssociationSportContract x) => x.EndsOn) with { Nullable = true, NotBefore = "starts_on" },
                CatalogFields.Of("agreed_amount", CatalogFieldKind.Fraction, (AssociationSportContract x) => x.AgreedAmount) with { Pattern = CatalogFields.AmountPattern, Nullable = true },
                CatalogFields.Of("agreed_period", CatalogFieldKind.Text, (AssociationSportContract x) => x.AgreedPeriod) with { MaxLength = 20, Nullable = true, Allowed = ["hour", "day", "month", "season", "total"] },
                CatalogFields.Of("description", CatalogFieldKind.Text, (AssociationSportContract x) => x.Description) with { MaxLength = 5000, Nullable = true },
                CatalogFields.Of("status", CatalogFieldKind.Text, (AssociationSportContract x) => x.Status) with { MaxLength = 20, Allowed = ["active", "ended"] },
            ],
            Extend = (entry, values) => values["original_name"] = entry.OriginalName,
        },
        new CatalogDefinition<AssociationSection>
        {
            Name = "sections",
            Fields =
            [
                CatalogFields.Code((AssociationSection x) => x.Code),
                CatalogFields.Name((AssociationSection x) => x.Name),
                CatalogFields.Of("cost_center_id", CatalogFieldKind.Reference, (AssociationSection x) => x.CostCenterId) with { Reference = CatalogReference.CostCenter, RequiredOnCreate = true, Unique = true },
                CatalogFields.Flag("is_active", (AssociationSection x) => x.IsActive),
            ],
        },
    ];
}
