// <copyright file="OperationCatalogs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Catalogs;

/// <summary>The catalogs of the activities, of the volunteers and of data protection.</summary>
public static class OperationCatalogs
{
    /// <summary>Gets the definitions.</summary>
    public static IReadOnlyList<ICatalogDefinition> All { get; } =
    [
        new CatalogDefinition<AssociationResource>
        {
            Name = "resources",
            Fields =
            [
                CatalogFields.Name((AssociationResource x) => x.Name),
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationResource x) => x.Kind) with { MaxLength = 30 },
                CatalogFields.Of("capacity", CatalogFieldKind.WholeNumber, (AssociationResource x) => x.Capacity) with { Nullable = true, Min = 1 },
                CatalogFields.Of("department_id", CatalogFieldKind.Reference, (AssociationResource x) => x.DepartmentId) with { Reference = CatalogReference.Department, Nullable = true },
                CatalogFields.Flag("is_active", (AssociationResource x) => x.IsActive),
            ],
        },
        new CatalogDefinition<AssociationAccessArea>
        {
            Name = "access-areas",
            Fields =
            [
                CatalogFields.Code((AssociationAccessArea x) => x.Code),
                CatalogFields.Name((AssociationAccessArea x) => x.Name),
                CatalogFields.Of("capacity", CatalogFieldKind.WholeNumber, (AssociationAccessArea x) => x.Capacity) with { Nullable = true, Min = 1 },
                CatalogFields.Of("department_id", CatalogFieldKind.Reference, (AssociationAccessArea x) => x.DepartmentId) with { Reference = CatalogReference.Department, Nullable = true },
                CatalogFields.Flag("check_fee", (AssociationAccessArea x) => x.CheckFee),
                CatalogFields.Flag("check_certificate", (AssociationAccessArea x) => x.CheckCertificate),
                CatalogFields.Flag("check_course", (AssociationAccessArea x) => x.CheckCourse),
                CatalogFields.Flag("is_active", (AssociationAccessArea x) => x.IsActive),
                CatalogFields.Of("required_certificate", CatalogFieldKind.Text, (AssociationAccessArea x) => x.RequiredCertificate) with { MaxLength = 20, Nullable = true, Allowed = ["non_competitive", "competitive"] },
                CatalogFields.Of("course_margin_minutes", CatalogFieldKind.WholeNumber, (AssociationAccessArea x) => x.CourseMarginMinutes) with { Min = 0, Max = 240 },
            ],
        },
        new CatalogDefinition<AssociationVolunteer>
        {
            Name = "volunteers",
            Fields =
            [
                CatalogFields.Of("member_id", CatalogFieldKind.Reference, (AssociationVolunteer x) => x.MemberId) with { Reference = CatalogReference.Member, RequiredOnCreate = true },
                CatalogFields.Of("activity", CatalogFieldKind.Text, (AssociationVolunteer x) => x.Activity) with { MaxLength = 255, RequiredOnCreate = true },
                CatalogFields.Of("category", CatalogFieldKind.Text, (AssociationVolunteer x) => x.Category) with { MaxLength = 100, Nullable = true },
                CatalogFields.Of("started_on", CatalogFieldKind.Date, (AssociationVolunteer x) => x.StartedOn) with { RequiredOnCreate = true },
                CatalogFields.Of("ended_on", CatalogFieldKind.Date, (AssociationVolunteer x) => x.EndedOn) with { Nullable = true, NotBefore = "started_on" },
                CatalogFields.Flag("is_occasional", (AssociationVolunteer x) => x.IsOccasional),
                CatalogFields.Of("insurer", CatalogFieldKind.Text, (AssociationVolunteer x) => x.Insurer) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("insurance_policy", CatalogFieldKind.Text, (AssociationVolunteer x) => x.InsurancePolicy) with { MaxLength = 100, Nullable = true },
                CatalogFields.Of("insurance_expires_on", CatalogFieldKind.Date, (AssociationVolunteer x) => x.InsuranceExpiresOn) with { Nullable = true },
                CatalogFields.Of("notes", CatalogFieldKind.Text, (AssociationVolunteer x) => x.Notes) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationVolunteerTraining>
        {
            Name = "volunteer-trainings",
            Fields =
            [
                CatalogFields.Of("volunteer_id", CatalogFieldKind.Reference, (AssociationVolunteerTraining x) => x.VolunteerId) with { Reference = CatalogReference.Volunteer, RequiredOnCreate = true },
                CatalogFields.Of("title", CatalogFieldKind.Text, (AssociationVolunteerTraining x) => x.Title) with { MaxLength = 255, RequiredOnCreate = true },
                CatalogFields.Of("completed_on", CatalogFieldKind.Date, (AssociationVolunteerTraining x) => x.CompletedOn) with { RequiredOnCreate = true },
                CatalogFields.Of("expires_on", CatalogFieldKind.Date, (AssociationVolunteerTraining x) => x.ExpiresOn) with { Nullable = true, NotBefore = "completed_on" },
            ],
        },
        new CatalogDefinition<AssociationShift>
        {
            Name = "shifts",
            Fields =
            [
                CatalogFields.Of("title", CatalogFieldKind.Text, (AssociationShift x) => x.Title) with { MaxLength = 255, RequiredOnCreate = true },
                CatalogFields.Of("service", CatalogFieldKind.Text, (AssociationShift x) => x.Service) with { MaxLength = 100, Nullable = true },
                CatalogFields.Of("location", CatalogFieldKind.Text, (AssociationShift x) => x.Location) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("starts_at", CatalogFieldKind.Moment, (AssociationShift x) => x.StartsAt) with { RequiredOnCreate = true },
                CatalogFields.Of("ends_at", CatalogFieldKind.Moment, (AssociationShift x) => x.EndsAt) with { RequiredOnCreate = true, NotBefore = "starts_at", Later = true },
                CatalogFields.Of("required_volunteers", CatalogFieldKind.WholeNumber, (AssociationShift x) => x.RequiredVolunteers) with { Min = 1, Max = 1000 },
                CatalogFields.Of("status", CatalogFieldKind.Text, (AssociationShift x) => x.Status) with { MaxLength = 20, Allowed = ["planned", "cancelled"] },
                CatalogFields.Of("notes", CatalogFieldKind.Text, (AssociationShift x) => x.Notes) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationCampaign>
        {
            Name = "campaigns",
            Fields =
            [
                CatalogFields.Code((AssociationCampaign x) => x.Code),
                CatalogFields.Name((AssociationCampaign x) => x.Name),
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationCampaign x) => x.Kind) with { MaxLength = 20, Allowed = ["regular", "occasional"] },
                CatalogFields.Of("purpose", CatalogFieldKind.Text, (AssociationCampaign x) => x.Purpose) with { MaxLength = 5000, Nullable = true },
                CatalogFields.Of("starts_on", CatalogFieldKind.Date, (AssociationCampaign x) => x.StartsOn) with { Nullable = true },
                CatalogFields.Of("ends_on", CatalogFieldKind.Date, (AssociationCampaign x) => x.EndsOn) with { Nullable = true, NotBefore = "starts_on" },
                CatalogFields.Of("target_amount", CatalogFieldKind.Fraction, (AssociationCampaign x) => x.TargetAmount) with { Pattern = CatalogFields.AmountPattern, Nullable = true },
                CatalogFields.Of("cost_center_id", CatalogFieldKind.Reference, (AssociationCampaign x) => x.CostCenterId) with { Reference = CatalogReference.CostCenter, Nullable = true },
                CatalogFields.Of("revenue_account_id", CatalogFieldKind.Reference, (AssociationCampaign x) => x.RevenueAccountId) with { Reference = CatalogReference.LedgerAccount, Nullable = true },
                CatalogFields.Of("expense_account_id", CatalogFieldKind.Reference, (AssociationCampaign x) => x.ExpenseAccountId) with { Reference = CatalogReference.LedgerAccount, Nullable = true },
                CatalogFields.Of("status", CatalogFieldKind.Text, (AssociationCampaign x) => x.Status) with { MaxLength = 20, Allowed = ["active", "closed"] },
            ],
        },
        new CatalogDefinition<AssociationLegalParameter>
        {
            Name = "legal-parameters",
            Fields =
            [
                CatalogFields.Of("code", CatalogFieldKind.Text, (AssociationLegalParameter x) => x.Code) with { MaxLength = 80, RequiredOnCreate = true, Pattern = "^[a-z0-9_.]+$" },
                CatalogFields.Of("year", CatalogFieldKind.WholeNumber, (AssociationLegalParameter x) => x.Year) with { RequiredOnCreate = true, Min = 2000, Max = 2100 },
                CatalogFields.Of("value", CatalogFieldKind.Text, (AssociationLegalParameter x) => x.Value) with { MaxLength = 100, RequiredOnCreate = true, Pattern = @"^-?\d{1,12}(\.\d{1,6})?$" },
                CatalogFields.Of("source_reference", CatalogFieldKind.Text, (AssociationLegalParameter x) => x.SourceReference) with { MaxLength = 500, RequiredOnCreate = true },
                CatalogFields.Of("notes", CatalogFieldKind.Text, (AssociationLegalParameter x) => x.Notes) with { MaxLength = 2000, Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationPrivacySubject>
        {
            Name = "privacy-subjects",
            IsPrivacy = true,
            Fields =
            [
                CatalogFields.Of("role", CatalogFieldKind.Text, (AssociationPrivacySubject x) => x.Role) with { MaxLength = 20, RequiredOnCreate = true, Allowed = ["controller", "processor", "dpo", "authorized", "other"] },
                CatalogFields.Of("name", CatalogFieldKind.Secret, (AssociationPrivacySubject x) => x.NameProtected) with { RequiredOnCreate = true, MaxLength = 255 },
                CatalogFields.Of("representative", CatalogFieldKind.Secret, (AssociationPrivacySubject x) => x.RepresentativeProtected) with { Nullable = true, MaxLength = 255 },
                CatalogFields.Of("tax_code", CatalogFieldKind.Secret, (AssociationPrivacySubject x) => x.TaxCodeProtected) with { Nullable = true, MaxLength = 32 },
                CatalogFields.Of("email", CatalogFieldKind.Secret, (AssociationPrivacySubject x) => x.EmailProtected) with { Nullable = true, MaxLength = 255, Pattern = @"^[^@\s]+@[^@\s]+$" },
                CatalogFields.Of("address", CatalogFieldKind.Secret, (AssociationPrivacySubject x) => x.AddressProtected) with { Nullable = true, MaxLength = 500 },
                CatalogFields.Of("member_id", CatalogFieldKind.Reference, (AssociationPrivacySubject x) => x.MemberId) with { Reference = CatalogReference.Member, Nullable = true },
                CatalogFields.Of("scope", CatalogFieldKind.Text, (AssociationPrivacySubject x) => x.Scope) with { MaxLength = 5000, Nullable = true },
                CatalogFields.Of("appointed_on", CatalogFieldKind.Date, (AssociationPrivacySubject x) => x.AppointedOn) with { Nullable = true },
                CatalogFields.Of("ended_on", CatalogFieldKind.Date, (AssociationPrivacySubject x) => x.EndedOn) with { Nullable = true },
            ],
        },
        new CatalogDefinition<AssociationDataAsset>
        {
            Name = "data-assets",
            IsPrivacy = true,
            Fields =
            [
                CatalogFields.Of("name", CatalogFieldKind.Text, (AssociationDataAsset x) => x.Name) with { MaxLength = 255, RequiredOnCreate = true },
                CatalogFields.Of("kind", CatalogFieldKind.Text, (AssociationDataAsset x) => x.Kind) with { MaxLength = 20, RequiredOnCreate = true, Allowed = ["physical", "digital", "human"] },
                CatalogFields.Of("location", CatalogFieldKind.Text, (AssociationDataAsset x) => x.Location) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("description", CatalogFieldKind.Text, (AssociationDataAsset x) => x.Description) with { MaxLength = 5000, Nullable = true },
                CatalogFields.Of("confidentiality", CatalogFieldKind.WholeNumber, (AssociationDataAsset x) => x.Confidentiality) with { RequiredOnCreate = true, Min = 1, Max = 4 },
                CatalogFields.Of("integrity", CatalogFieldKind.WholeNumber, (AssociationDataAsset x) => x.Integrity) with { RequiredOnCreate = true, Min = 1, Max = 4 },
                CatalogFields.Of("availability", CatalogFieldKind.WholeNumber, (AssociationDataAsset x) => x.Availability) with { RequiredOnCreate = true, Min = 1, Max = 4 },
                CatalogFields.Of("owner", CatalogFieldKind.Text, (AssociationDataAsset x) => x.Owner) with { MaxLength = 255, Nullable = true },
                CatalogFields.Of("activity_family_ids", CatalogFieldKind.IdList, (AssociationDataAsset x) => x.ActivityFamilyIdsJson) with { Nullable = true },
            ],
            Extend = (entry, values) => values["rating"] = Math.Max(entry.Confidentiality, Math.Max(entry.Integrity, entry.Availability)),
        },
    ];
}
