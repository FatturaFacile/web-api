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
}
