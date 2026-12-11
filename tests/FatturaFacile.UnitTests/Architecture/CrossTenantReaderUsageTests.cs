// <copyright file="CrossTenantReaderUsageTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.PublicSigning;
using FatturaFacile.Application.Ecommerce.Webhooks;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Scim;
using FatturaFacile.Application.Mobile.Devices;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.Application.Quoting.Portal;
using FatturaFacile.Application.Quoting.Signing;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Application.SwissEbill.Webhooks;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.UnitTests.Architecture;

public sealed class CrossTenantReaderUsageTests
{
    [Fact]
    public void OnlyTheReviewedTypesCanReadAcrossTenants()
    {
        // A new entry here is a security decision: its predicate is the only tenant isolation of that read.
        string[] reviewed =
        [
            nameof(AuthenticateScimTokenCommandHandler),
            nameof(ContractSigningGate),
            nameof(InvitationLookup),
            nameof(MobileDeviceGate),
            nameof(ProcessEcommerceWebhookCommandHandler),
            nameof(ProcessEbillWebhookCommandHandler),
            nameof(PublicQuoteGate),
            nameof(ReceiveQuoteSignatureWebhookCommandHandler),
            nameof(RfqPortalAccess),
            nameof(SecurityAuditWriter),
            nameof(SecurityPolicyProvider),
            nameof(SubscriptionPortalGate),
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
