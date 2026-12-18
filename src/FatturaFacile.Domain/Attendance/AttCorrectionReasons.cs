// <copyright file="AttCorrectionReasons.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Attendance;

/// <summary>Why an employee asks for a correction (giustificativo di mancata timbratura).</summary>
public static class AttCorrectionReasons
{
    /// <summary>The employee forgot to punch.</summary>
    public const string ForgotToClock = "forgot_to_clock";

    /// <summary>The badge reader did not work.</summary>
    public const string BadgeMalfunction = "badge_malfunction";

    /// <summary>The employee was with a client.</summary>
    public const string ExternalClientMeeting = "external_client_meeting";

    /// <summary>The connection failed.</summary>
    public const string ConnectivityIssue = "connectivity_issue";

    /// <summary>Another reason, explained in the notes.</summary>
    public const string Other = "other";

    /// <summary>Gets the reasons.</summary>
    public static IReadOnlyList<string> All { get; } = [ForgotToClock, BadgeMalfunction, ExternalClientMeeting, ConnectivityIssue, Other];
}
