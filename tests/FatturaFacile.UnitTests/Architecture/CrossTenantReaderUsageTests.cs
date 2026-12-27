// <copyright file="CrossTenantReaderUsageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Academy.Certificates;
using FatturaFacile.Application.Academy.Classroom;
using FatturaFacile.Application.AdventureParks.Waivers;
using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.Ecommerce.Webhooks;
using FatturaFacile.Application.Governance;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Integrations;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Portal.Common;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Application.Reports.Tracking;
using FatturaFacile.Application.Sales.Cpq;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Application.Wms.VlmRequests;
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
        string[] reviewed =
        [
            nameof(ApiKeyAuthenticator),
            nameof(AuthenticateScimTokenCommandHandler),
            nameof(ContractSigningGate),
            nameof(CreateClassroomCohortCommandHandler),
            nameof(GovernanceSodStore),
            nameof(InvitationLookup),
            nameof(MobileDeviceGate),
            nameof(PortalBrandingResolver),
            nameof(PortalTokenService),
            nameof(ProcessEcommerceWebhookCommandHandler),
            nameof(ProcessEbillWebhookCommandHandler),
            nameof(PublicQuoteGate),
            nameof(QuoteSignatureLinks),
            nameof(ReceiveVlmCallbackCommandHandler),
            nameof(ReceiveQuoteSignatureWebhookCommandHandler),
            nameof(ReportTrackingScope),
            nameof(RfqPortalAccess),
            nameof(SecurityAuditWriter),
            nameof(SecurityPolicyProvider),
            nameof(SubscriptionPortalGate),
            nameof(VerifyAcademyCertificateQueryHandler),
            nameof(WaiverAccess),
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
