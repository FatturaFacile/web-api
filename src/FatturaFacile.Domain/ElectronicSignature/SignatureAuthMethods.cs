// <copyright file="SignatureAuthMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ElectronicSignature;

/// <summary>How a recipient proves who they are.</summary>
public static class SignatureAuthMethods
{
    /// <summary>The personal link sent by e-mail.</summary>
    public const string EmailLink = "email_link";

    /// <summary>A one-time code sent by SMS.</summary>
    public const string SmsOtp = "sms_otp";

    /// <summary>A push to the mobile app of the provider.</summary>
    public const string MobileApp = "mobile_app";

    /// <summary>Italian SPID or CIE.</summary>
    public const string SpidCie = "spid_cie";

    /// <summary>SwissID.</summary>
    public const string SwissId = "swiss_id";

    /// <summary>Video identification.</summary>
    public const string VideoId = "video_id";

    /// <summary>A signature written on a tablet in presence of an operator.</summary>
    public const string GraphometricTablet = "graphometric_tablet";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [EmailLink, SmsOtp, MobileApp, SpidCie, SwissId, VideoId, GraphometricTablet];
}
