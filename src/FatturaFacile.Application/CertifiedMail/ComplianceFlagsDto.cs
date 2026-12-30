// <copyright file="ComplianceFlagsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// The Swiss compliance flags of a mailbox.
/// </summary>
public sealed class ComplianceFlagsDto
{
    /// <summary>Gets or sets a value indicating whether ZertES applies.</summary>
    public bool Zertes { get; set; }

    /// <summary>Gets or sets a value indicating whether OEl-LP applies.</summary>
    public bool OelLp { get; set; }

    /// <summary>Gets or sets a value indicating whether SchKG applies.</summary>
    public bool Schkg { get; set; }

    /// <summary>Gets or sets a value indicating whether LP applies.</summary>
    public bool Lp { get; set; }
}
