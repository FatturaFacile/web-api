// <copyright file="EbillErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SwissEbill.Common;

/// <summary>
/// The stable error codes of the Swiss eBill module (Laravel "EbillException").
/// </summary>
public static class EbillErrors
{
    /// <summary>The issuer does not exist.</summary>
    public const string IssuerNotFound = "issuer_not_found";

    /// <summary>The default issuer cannot be deleted.</summary>
    public const string IssuerIsDefault = "issuer_is_default";

    /// <summary>An issuer with transmissions cannot be deleted.</summary>
    public const string IssuerInUse = "issuer_in_use";

    /// <summary>The company has no eBill settings.</summary>
    public const string NotConfigured = "not_configured";

    /// <summary>eBill is not enabled for the company.</summary>
    public const string EbillDisabled = "ebill_disabled";

    /// <summary>The sandbox simulator is not available.</summary>
    public const string SandboxNotAllowed = "sandbox_not_allowed";

    /// <summary>The gateway refused the request.</summary>
    public const string GatewayError = "gateway_error";

    /// <summary>The gateway cannot be reached right now.</summary>
    public const string GatewayUnavailable = "gateway_unavailable";
}
