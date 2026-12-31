// <copyright file="WebhookPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Integrations.Webhooks;

/// <summary>The limits of the outbound webhooks (Laravel "config/webhooks.php").</summary>
public static class WebhookPolicy
{
    /// <summary>The only payload version.</summary>
    public const string PayloadVersion = "v1";

    /// <summary>The prefix of a signing secret.</summary>
    public const string SecretPrefix = "whsec_";

    /// <summary>The event of a test ping.</summary>
    public const string PingEvent = "webhook.ping";

    /// <summary>Failed attempts after which a delivery is a dead letter.</summary>
    public const int MaxAttempts = 8;

    /// <summary>The first retry delay in seconds.</summary>
    public const int BackoffBaseSeconds = 30;

    /// <summary>The longest retry delay in seconds.</summary>
    public const int BackoffMaxSeconds = 21600;

    /// <summary>Consecutive failed attempts after which an endpoint is disabled.</summary>
    public const int AutoDisableAfterFailures = 20;

    /// <summary>The endpoints of one tenant.</summary>
    public const int MaxEndpointsPerTenant = 20;

    /// <summary>Hours the previous secret signs after a rotation, by default.</summary>
    public const int DefaultSecretOverlapHours = 24;

    /// <summary>The longest overlap in hours.</summary>
    public const int MaxSecretOverlapHours = 168;

    /// <summary>Seconds after which a claimed delivery can be claimed again.</summary>
    public const int ClaimTimeoutSeconds = 120;

    /// <summary>Deliveries of one tenant sent in one worker pass (a pass runs four times a minute, about 300 a minute).</summary>
    public const int TenantBatchSize = 75;

    /// <summary>Days a successful delivery is kept.</summary>
    public const int SucceededRetentionDays = 30;

    /// <summary>Days a dead letter is kept.</summary>
    public const int DeadRetentionDays = 90;

    /// <summary>Days a test ping is kept.</summary>
    public const int TestRetentionDays = 7;

    /// <summary>The age of a signature a receiver should reject.</summary>
    public const int SignatureToleranceSeconds = 300;

    /// <summary>The seconds to wait after a number of failed attempts, jitter excluded.</summary>
    /// <param name="failedAttempts">The failed attempts.</param>
    /// <returns>The delay.</returns>
    public static int BackoffSeconds(int failedAttempts) =>
        (int)Math.Min(BackoffBaseSeconds * Math.Pow(2, Math.Clamp(failedAttempts - 1, 0, 30)), BackoffMaxSeconds);
}
