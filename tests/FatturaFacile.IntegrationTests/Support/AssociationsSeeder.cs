// <copyright file="AssociationsSeeder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>Seeds the data of the member records, enrolment and access administration tests.</summary>
public static class AssociationsSeeder
{
    /// <summary>Seeds a fresh association.</summary>
    /// <param name="factory">The API factory.</param>
    /// <returns>The identifiers.</returns>
    public static Task<AssociationsSeed> SeedAssociationAsync(this AssociationsFactory factory)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedCoreAsync(factory);
    }

    private static async Task<AssociationsSeed> SeedCoreAsync(AssociationsFactory factory)
    {
        var world = await factory.SeedInvoicingWorldAsync("AssociationsT28" + Guid.NewGuid().ToString("N")[..6]);
        await using var scope = factory.Services.CreateAsyncScope();
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var files = scope.ServiceProvider.GetRequiredService<IAssociationFileStore>();
        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var tenant = world.Tenant;
        var protector = scope.ServiceProvider.GetRequiredService<ISecretProtector>();

        T Add<T>(T entity)
            where T : class, Domain.Primitives.ITenantEntity
        {
            entity.AssignTenant(tenant);
            _ = db.Add(entity);
            return entity;
        }

        var adultContact = new Contact(ContactTypes.Customer, "CH");
        adultContact.SetLegalProfile(legalType: null, companyName: null, "Giulia", "Bianchi");
        adultContact.SetChannels("giulia@example.com", null);
        _ = Add(adultContact);
        var minorContact = new Contact(ContactTypes.Customer, "CH");
        minorContact.SetLegalProfile(legalType: null, companyName: null, "Luca", "Bianchi");
        _ = Add(minorContact);

        var adult = Add(new AssociationMember { ContactId = adultContact.Id, BirthDateProtected = protector.Protect("1990-05-10") });
        var minor = Add(new AssociationMember { ContactId = minorContact.Id, BirthDateProtected = protector.Protect(today.AddYears(-10).ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)) });
        var guardianship = Add(new AssociationGuardianship { MinorMemberId = minor.Id, GuardianContactId = adultContact.Id, IsPrimary = true });
        var authorization = Add(new AssociationAuthorization { MinorMemberId = minor.Id, GuardianshipId = guardianship.Id, Title = "Trip", Body = "Consent", BodyHash = "abc" });

        var documentPath = $"tenants/{tenant:N}/associations/documents/{Guid.NewGuid():N}.pdf";
        await files.SaveAsync(documentPath, "%PDF-1.4 test"u8.ToArray(), CancellationToken.None);
        var document = Add(new AssociationMemberDocument { MemberId = adult.Id, Title = "Rules", Path = documentPath, OriginalName = "rules.pdf", MimeType = "application/pdf", VisibleToMember = true });
        var hidden = Add(new AssociationMemberDocument { MemberId = adult.Id, Title = "Internal", Path = documentPath, OriginalName = "internal.pdf" });

        var fee = Add(new AssociationFeeAssignment { MemberId = adult.Id, PayerContactId = adultContact.Id, Description = "Annual fee", StartsOn = today, GrossAmount = 120m, NetAmount = 120m });
        var instalment = Add(new AssociationFeeInstalment { FeeAssignmentId = fee.Id, Sequence = 1, DueOn = today.AddDays(10), Amount = 120m });

        var area = Add(new AssociationAccessArea { Code = "HALL", Name = "Hall", Capacity = 20 });
        _ = Add(new AssociationAreaPresence { AreaId = area.Id, MemberId = adult.Id, EnteredAt = DateTime.UtcNow });

        var year = Add(new AssociationYear { Code = "Y1", Name = "Season", StartsOn = new DateOnly(today.Year, 1, 1), EndsOn = new DateOnly(today.Year, 12, 31) });
        var plan = Add(new AssociationFeePlan { Code = "P1", Name = "Membership fee", Frequency = "annual", Amount = 50m });
        var registryType = Add(new AssociationRegistryType { Code = "cand", Name = "Candidate", Kind = AssociationRegistryType.CandidateKind });
        var type = Add(new AssociationMembershipType { Code = "STD", Name = "Standard", FeePlanId = plan.Id, RegistryTypeId = registryType.Id });

        AssociationEnrolmentForm Form(string approvalMode, bool active) => Add(new AssociationEnrolmentForm
        {
            PublicToken = Guid.NewGuid().ToString("N"),
            Title = "Join us",
            YearId = year.Id,
            MembershipTypeId = type.Id,
            ApprovalMode = approvalMode,
            IsActive = active,
            FieldsJson = /*lang=json,strict*/ """[{"code":"size","type":"select","required":true,"options":["S","M"]}]""",
        });

        var form = Form(AssociationEnrolmentForm.AutomaticApproval, active: true);
        var boardForm = Form(AssociationEnrolmentForm.BoardApproval, active: true);
        var closedForm = Form(AssociationEnrolmentForm.AutomaticApproval, active: false);
        var required = Add(new AssociationEnrolmentFormDocument { FormId = form.Id, Title = "Certificate", Mode = AssociationEnrolmentFormDocument.RequiredMode });
        var template = Add(new AssociationEnrolmentFormDocument { FormId = form.Id, Title = "Rules", Mode = AssociationEnrolmentFormDocument.DownloadOnlyMode, Path = documentPath, OriginalName = "rules.pdf", SortOrder = 1 });

        var rawToken = $"area_{Guid.NewGuid():N}";
        var token = new PortalAccessToken(adultContact.Id, PortalTokenService.HashToken(rawToken), AssociationAreaTokenService.TokenType, DateTime.UtcNow.AddDays(7), isSingleUse: false);
        token.AssignTenant(tenant);
        _ = db.PortalAccessTokens.Add(token);
        _ = await db.SaveChangesAsync();

        return new AssociationsSeed(
            world,
            rawToken,
            adult.Id,
            minor.Id,
            authorization.Id,
            document.Id,
            hidden.Id,
            instalment.Id,
            area.Id,
            form.PublicToken,
            boardForm.PublicToken,
            closedForm.PublicToken,
            required.Id,
            template.Id);
    }
}
