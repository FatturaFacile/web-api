// <copyright file="EbillWebhookAuthModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.SwissEbill;

/// <summary>
/// How a webhook call of the gateway proves who it is.
/// </summary>
public static class EbillWebhookAuthModes
{
    /// <summary>An HMAC-SHA256 signature of the body.</summary>
    public const string HmacSha256 = "hmac_sha256";

    /// <summary>A JWS signed with HS256.</summary>
    public const string JwsHs256 = "jws_hs256";

    /// <summary>A pinned client certificate.</summary>
    public const string MutualTls = "mutual_tls";

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [HmacSha256, JwsHs256, MutualTls];
}
