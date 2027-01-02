// <copyright file="AssociationsRegistration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Enrolment;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.Application.Associations;

/// <summary>
/// Registers the services of the Associations module.
/// </summary>
public static class AssociationsRegistration
{
    /// <summary>
    /// Adds the Associations module services to the container.
    /// </summary>
    /// <param name="services">The service collection.</param>
    /// <returns>The same service collection.</returns>
    public static IServiceCollection AddAssociations(this IServiceCollection services)
    {
        ArgumentNullException.ThrowIfNull(services);
        _ = services.AddOptions<AssociationOptions>();
        _ = services.AddScoped<AssociationAccessDeviceAuthenticator>();
        _ = services.AddScoped<AssociationInstructorCourseLookup>();
        _ = services.AddScoped<AssociationAreaTokenService>();
        _ = services.AddScoped<AssociationCredentialService>();
        _ = services.AddScoped<AssociationCourseCalendar>();
        _ = services.AddScoped<AssociationFeeStandingService>();
        _ = services.AddScoped<AssociationCertificateService>();
        _ = services.AddScoped<AssociationFeeAssigner>();
        _ = services.AddScoped<FeeCampaigns.FeeCampaignMemberNames>();
        _ = services.AddScoped<FeeCampaigns.FeeCampaignPlanner>();
        _ = services.AddScoped<FeeCampaigns.FeeCampaignTotals>();
        _ = services.AddScoped<FeeCampaigns.FeeCampaignRunner>();
        _ = services.AddScoped<FeeCampaigns.FeeNoticeDocument>();
        _ = services.AddScoped<Funds.FundLedger>();
        _ = services.AddScoped<Privacy.PrivacyDocuments>();
        _ = services.AddScoped<DataSubjects.DataSubjectRequests>();
        _ = services.AddScoped<DataSubjects.MemberErasureService>();
        _ = services.AddScoped<Receipts.ReceiptPdfDocument>();
        _ = services.AddScoped<AssociationAttendanceRecorder>();
        _ = services.AddScoped<AssociationCourseRoster>();
        _ = services.AddScoped<AssociationMembershipActivator>();
        _ = services.AddScoped<AssociationFeePaymentRecorder>();
        _ = services.AddScoped<AssociationFeeLedgerBridge>();
        _ = services.AddScoped<AssociationPaymentLinkOpener>();
        _ = services.AddScoped<Lex398.Lex398Register>();
        _ = services.AddScoped<AssociationAreaLinkSender>();
        _ = services.AddScoped<EnrolmentFormResolver>();
        _ = services.AddScoped<EnrolmentCandidateRegistrar>();
        _ = services.AddScoped<AssociationApplicationDecider>();
        _ = services.AddScoped<AssociationBoardAgenda>();
        _ = services.AddScoped<Ballots.AssociationBallotTally>();
        _ = services.AddScoped<Ballots.AssociationBallotVoting>();
        _ = services.AddScoped<Books.LegalBookBuilder>();
        _ = services.AddScoped<AssociationCapabilityGate>();
        _ = services.AddScoped<Meetings.MeetingRoster>();
        _ = services.AddScoped<Meetings.MeetingDocumentSender>();
        _ = services.AddScoped<Meetings.MeetingDeliveryPages>();
        _ = services.AddScoped<MeetingMinutes.MinutesDocument>();
        _ = services.AddScoped<Meetings.MeetingTexts>();
        _ = services.AddScoped<Meetings.MeetingLetters>();
        _ = services.AddScoped<Members.MemberCustomFieldRules>();
        _ = services.AddScoped<Members.MemberPresenter>();
        _ = services.AddScoped<Members.MemberQueries>();
        _ = services.AddScoped<Meetings.MeetingMinutesWriter>();
        _ = services.AddScoped<Catalogs.CatalogReferences>();
        _ = services.AddScoped<Catalogs.CatalogSupport>();
        _ = services.AddScoped<Catalogs.CatalogOpener>();
        _ = services.AddScoped<Certificates.CertificateListing>();
        _ = services.AddScoped<AssociationJurisdiction>();
        _ = services.AddScoped<RegistryImports.RegistryDuplicateDetector>();
        return services;
    }
}
