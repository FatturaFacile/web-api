// <copyright file="PiiEntityTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AiGovernance;

/// <summary>
/// The kinds of personal data the redactor detects (Laravel "PiiEntityType").
/// </summary>
public static class PiiEntityTypes
{
    /// <summary>Bank account.</summary>
    public const string Iban = "IBAN";

    /// <summary>Swiss social insurance number.</summary>
    public const string Avs = "AVS";

    /// <summary>Swiss company identifier.</summary>
    public const string Uid = "UID";

    /// <summary>Italian fiscal code.</summary>
    public const string Cf = "CF";

    /// <summary>Italian VAT number.</summary>
    public const string Piva = "PIVA";

    /// <summary>Email address.</summary>
    public const string Email = "EMAIL";

    /// <summary>Phone number.</summary>
    public const string Phone = "PHONE";

    /// <summary>Payment card.</summary>
    public const string Card = "CARD";

    /// <summary>Date of birth.</summary>
    public const string Dob = "DOB";

    /// <summary>IP address.</summary>
    public const string Ip = "IP";

    /// <summary>Postal address.</summary>
    public const string Addr = "ADDR";

    /// <summary>Person name.</summary>
    public const string Per = "PER";

    /// <summary>Organisation name.</summary>
    public const string Org = "ORG";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 16;

    /// <summary>Gets every kind.</summary>
    public static IReadOnlyList<string> All { get; } = [Iban, Avs, Uid, Cf, Piva, Email, Phone, Card, Dob, Ip, Addr, Per, Org];

    /// <summary>Gets the weight of a kind when two detections overlap: the higher wins.</summary>
    /// <param name="type">The kind.</param>
    /// <returns>The priority.</returns>
    public static int Priority(string type) => type switch
    {
        Iban => 100,
        Avs or Uid => 95,
        Cf or Email => 90,
        Piva => 85,
        Card => 80,
        Per or Org => 70,
        Ip or Dob => 60,
        Phone => 50,
        _ => 40,
    };

    /// <summary>Determines whether the balanced mode redacts a kind: organisations, addresses, dates of birth and IP addresses are redacted by the strict mode only.</summary>
    /// <param name="type">The kind.</param>
    /// <returns>True when the balanced mode redacts the kind.</returns>
    public static bool IsRedactedWhenBalanced(string type) => type is not (Org or Addr or Dob or Ip);
}
