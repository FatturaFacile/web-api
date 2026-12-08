// <copyright file="ItalianVatCuStatuses.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianVat;

/// <summary>
/// The statuses of a Certificazione Unica.
/// </summary>
public static class ItalianVatCuStatuses
{
    /// <summary>The certification does not validate.</summary>
    public const string Draft = "draft";

    /// <summary>The certification validates and can be issued.</summary>
    public const string Validated = "validated";

    /// <summary>The certification was issued and is no longer rebuilt.</summary>
    public const string Issued = "issued";
}
