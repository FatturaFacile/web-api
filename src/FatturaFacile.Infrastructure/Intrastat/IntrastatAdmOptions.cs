// <copyright file="IntrastatAdmOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Intrastat;

/// <summary>Where the telematic file goes and how to authenticate ("Intrastat:Adm"); credentials come from the environment.</summary>
public sealed class IntrastatAdmOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Intrastat:Adm";

    /// <summary>Gets or sets the https endpoint.</summary>
    public string? Url { get; set; }

    /// <summary>Gets or sets the authentication: "none", "bearer" or "basic".</summary>
    public string Auth { get; set; } = "none";

    /// <summary>Gets or sets the bearer token.</summary>
    public string? Token { get; set; }

    /// <summary>Gets or sets the user name of the basic authentication.</summary>
    public string? Username { get; set; }

    /// <summary>Gets or sets the password of the basic authentication.</summary>
    public string? Password { get; set; }

    /// <summary>Gets or sets the JSON property of the answer that holds the protocol.</summary>
    public string ProtocolJsonKey { get; set; } = "protocol";
}
