// <copyright file="AssociationsFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with a payment webhook secret, a temporary file store and generous enrolment limits.</summary>
public sealed class AssociationsFactory : ApiFactory
{
    /// <summary>The test secret that signs the payment callbacks.</summary>
    public const string WebhookSecret = "associations-test-webhook-secret";

    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Associations:PaymentWebhookSecret"] = WebhookSecret;
        settings["AssociationStorage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-associations", Guid.NewGuid().ToString("N"));
        settings["RateLimiting:AssociationEnrolmentPermitsPerMinute"] = "1000";
        settings["RateLimiting:AssociationPublicPermitsPerMinute"] = "1000";
        settings["RateLimiting:AssociationPaymentPermitsPerMinute"] = "1000";
    }
}
