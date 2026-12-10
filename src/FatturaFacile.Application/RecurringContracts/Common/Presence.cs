// <copyright file="Presence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// Whether a field of a form has to be sent.
/// </summary>
public enum Presence
{
    /// <summary>The field may be left out or null.</summary>
    Optional = 0,

    /// <summary>The field must be sent and filled (the "required" rule).</summary>
    Required = 1,

    /// <summary>The field may be left out, but when sent it must be filled (the "sometimes|required" rule).</summary>
    RequiredWhenSent = 2,
}
