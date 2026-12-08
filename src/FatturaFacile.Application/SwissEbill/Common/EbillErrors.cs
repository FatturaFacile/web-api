// <copyright file="EbillErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// The stable error codes of the Swiss eBill module (also the "problems.{code}" translation keys).
/// </summary>
public static class EbillErrors
{
    /// <summary>The issuer does not exist.</summary>
    public const string IssuerNotFound = "issuer_not_found";

    /// <summary>The default issuer cannot be deleted.</summary>
    public const string IssuerIsDefault = "issuer_is_default";

    /// <summary>The issuer has transmissions.</summary>
    public const string IssuerInUse = "issuer_in_use";

    /// <summary>The company has no eBill settings.</summary>
    public const string NotConfigured = "not_configured";

    /// <summary>eBill is not enabled.</summary>
    public const string EbillDisabled = "ebill_disabled";

    /// <summary>The simulator is refused.</summary>
    public const string SandboxNotAllowed = "sandbox_not_allowed";

    /// <summary>The gateway refused the request.</summary>
    public const string GatewayError = "gateway_error";

    /// <summary>The gateway cannot be reached right now.</summary>
    public const string GatewayUnavailable = "gateway_unavailable";

    /// <summary>The invoice already has a live transmission.</summary>
    public const string AlreadyTransmitted = "already_transmitted";

    /// <summary>The transmission cannot be revised.</summary>
    public const string CannotRevise = "cannot_revise";

    /// <summary>The transmission cannot be retried.</summary>
    public const string CannotRetry = "cannot_retry";

    /// <summary>The transmission cannot be recalled.</summary>
    public const string CannotCancel = "cannot_cancel";

    /// <summary>No payload is stored.</summary>
    public const string PayloadUnavailable = "payload_unavailable";

    /// <summary>Mandatory data of the payload is missing or invalid.</summary>
    public const string PayloadInvalid = "payload_invalid";

    /// <summary>The webhook signature is not valid.</summary>
    public const string InvalidSignature = "invalid_signature";

    /// <summary>The webhook address does not exist.</summary>
    public const string UnknownWebhook = "unknown_webhook";

    /// <summary>No transmission carries the transaction.</summary>
    public const string UnknownTransaction = "unknown_transaction";

    /// <summary>The webhook body cannot be read.</summary>
    public const string PayloadUnreadable = "payload_unreadable";

    /// <summary>The participant is not in the directory.</summary>
    public const string ParticipantNotFound = "participant_not_found";
}
