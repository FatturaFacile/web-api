// <copyright file="CrossTenantReaderUsageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Certificates;
using FatturaFacile.Application.Academy.Classroom;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Application.ArtisanalGelato.Showcase;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Associations.Network;
using FatturaFacile.Application.Associations.Payments;
using FatturaFacile.Application.Attendance;
using FatturaFacile.Application.Communication;
using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.Ecommerce.Webhooks;
using FatturaFacile.Application.ElectronicSignature;
using FatturaFacile.Application.FiscalPrinters;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.HumanResources.Recruiting;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Intercompany;
using FatturaFacile.Application.InventoryOptimization;
using FatturaFacile.Application.ManufacturingEdge.Telemetry;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.OcrExtraction;
using FatturaFacile.Application.OmnichannelMessaging;
using FatturaFacile.Application.OpenApiInvoice;
using FatturaFacile.Application.PagoPa;
using FatturaFacile.Application.PagoPaEbillHub;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Platform.Notifications;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Application.Reports.Tracking;
using FatturaFacile.Application.ReturnableItems;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Application.Wms.VlmRequests;
using FatturaFacile.Application.Workflows.Remote;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Architecture;

public sealed class CrossTenantReaderUsageTests
{
    [Fact]
    public void OnlyTheReviewedTypesCanReadAcrossTenants()
    {
        // A new entry here is a security decision: its predicate is the only tenant isolation of that read.
        // CreateClassroomCohortCommandHandler only counts the cohorts holding a random join code (no row is returned).
        // QuoteSignatureLinks finds a request by the hash of its secret token; ReportTrackingScope opens a delivery or a preference by the
        // unguessable identifier of its public tracking link and then pins the request to the tenant that owns it.
        // VerifyAcademyCertificateQueryHandler reads a certificate by its public verification code; WaiverAccess opens a ticket by its secret public token.
        // ReceiveVlmCallbackCommandHandler opens the lift named by the callback URL and only goes on when the HMAC signature of the body, made with
        // the secret of that lift, is valid; it then pins the request to the tenant that owns the lift.
        // ApiKeyAuthenticator finds an API key by the SHA-256 hash of its random token and then pins the request to the tenant of the key.
        // GovernanceSodStore serves segregation of duties: every predicate names the active company or the company of the membership
        // being assigned (which the caller is entitled to, having just authorized the assignment).
        // Public links, webhooks, devices and kiosks (association, attendance, careers, e-signature, gateway, payslip, workflow approval and
        // the webhook handlers) find one record by a secret, a signature or a hash of it, and then pin the request to the tenant of that record.
        // GetOcrSourceQueryHandler and GetOmniMediaQueryHandler are reached only through a signed or tokened address; the public gelato book
        // and the public signature verification show only what is published under the given company, code or file hash.
        // The background finders (campaigns, omnichannel fallbacks, notifications) return identifiers to process inside their own tenant.
        // Affiliation, network figures, inter-company and transfer pricing reads name the active company or the group in their predicates.
        // A purchasing consortium joins companies by consent: its reads name the invited company or the members that accepted the invitation,
        // and the statements name the company being charged.
        // RtiPortalHandlers opens a statement link by the hash of its random token, refuses an expired one and pins the request to its company.
        // CrmIntakeAuthenticator finds an active lead source by its identifier or a web-to-lead address by its token, pins the request to
        // the company that owns it, and the delivery is only accepted with a signature, API key or secret of that record.
        // DockPublicHandlers opens a booking by the hash of its link token, by its random gate code or by its reference together with a plate
        // of the vehicle (the public controller is rate limited), then pins the request to the tenant of the booking.
        // DockBookingHandlers only counts the bookings holding a new random reference (no row is returned).
        // SupplierPortalAuthStore serves the anonymous supplier sign-in: a link is found by the hash of its secret token and the accounts by
        // their normalized address, which only ever receives its own code; the request is then pinned to the company of that record.
        string[] reviewed =
        [
            nameof(ApiKeyAuthenticator),
            nameof(AssociationAccessDeviceAuthenticator),
            nameof(AttendanceTerminals),
            nameof(AuthenticateScimTokenCommandHandler),
            nameof(CareersTenantResolver),
            nameof(ConsortiumDemandCollector),
            nameof(ContractSigningGate),
            nameof(CreateClassroomCohortCommandHandler),
            nameof(FatturaFacile.Application.Crm.Intake.CrmIntakeAuthenticator),
            nameof(FatturaFacile.Application.DockScheduling.DockBookingHandlers),
            nameof(FatturaFacile.Application.DockScheduling.DockPublicHandlers),
            nameof(EnrolmentFormResolver),
            nameof(GatewayAuthenticator),
            nameof(GetNetworkFiguresQueryHandler),
            nameof(GetOcrSourceQueryHandler),
            nameof(GetOmniMediaQueryHandler),
            nameof(GetPublicGelatoShowcaseBookQueryHandler),
            nameof(GovernanceSodStore),
            nameof(HandlePaymentCallbackCommandHandler),
            nameof(IntercompanyHookReaders),
            nameof(InvitationLookup),
            nameof(ListConsortiumInvitationsQueryHandler),
            nameof(ListDueCampaignsQueryHandler),
            nameof(ListDueOmniFallbacksQueryHandler),
            nameof(ListOwnStatementsQueryHandler),
            nameof(MobileDeviceGate),
            nameof(NotificationWorkFinder),
            nameof(OpenPayslipLinkQueryHandler),
            nameof(FatturaFacile.Application.CollaborationWorkspace.ChatActors),
            nameof(FatturaFacile.Application.CollaborationWorkspace.DecideByCardCommandHandler),
            nameof(PortalBrandingResolver),
            nameof(PortalTokenService),
            nameof(ProcessArubaWebhookCommandHandler),
            nameof(ProcessEbillHubWebhookCommandHandler),
            nameof(ProcessEbillWebhookCommandHandler),
            nameof(ProcessEcommerceWebhookCommandHandler),
            nameof(ProcessPagoPaWebhookCommandHandler),
            nameof(PublicQuoteGate),
            nameof(QuoteSignatureLinks),
            nameof(FatturaFacile.Application.Communication.ReceiveInboundEmailCommandHandler),
            nameof(FatturaFacile.Application.OcrExtraction.ReceiveInboundEmailCommandHandler),
            nameof(ReceiveOaiWebhookCommandHandler),
            nameof(ReceiveOmniWebhookCommandHandler),
            nameof(ReceiveQuoteSignatureWebhookCommandHandler),
            nameof(ReceiveSignatureWebhookCommandHandler),
            nameof(ReceiveTerminalCallbackCommandHandler),
            nameof(ReceiveVlmCallbackCommandHandler),
            nameof(ReportTrackingScope),
            nameof(RequestAffiliationCommandHandler),
            nameof(RespondConsortiumInvitationCommandHandler),
            nameof(RfqPortalAccess),
            nameof(RtiPortalHandlers),
            nameof(RunParties),
            nameof(SecurityAuditWriter),
            nameof(SecurityPolicyProvider),
            nameof(SignatureVerifier),
            nameof(SigningGate),
            nameof(SubscriptionPortalGate),
            nameof(FatturaFacile.Application.SupplierPortals.SupplierPortalAuthStore),
            nameof(UpdateRecruitingConfigurationCommandValidator),
            nameof(VerifyAcademyCertificateQueryHandler),
            nameof(VerifyOmniWebhookQueryHandler),
            nameof(WaiverAccess),
            nameof(WorkflowRemoteApprovalGate),
        ];

        var users = typeof(SecurityPolicyProvider).Assembly.GetTypes()
            .Where(type => type.GetConstructors()
                .SelectMany(c => c.GetParameters())
                .Any(p => p.ParameterType.IsGenericType && p.ParameterType.GetGenericTypeDefinition() == typeof(ICrossTenantReader<>)))
            .Select(type => type.Name)
            .Order(StringComparer.Ordinal);

        Assert.Equal(reviewed.Order(StringComparer.Ordinal), users);
    }
}
