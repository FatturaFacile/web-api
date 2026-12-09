// <copyright file="IAcademyLocaleRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Academy.Common;

/// <summary>
/// A request with the optional language of the answer.
/// </summary>
public interface IAcademyLocaleRequest
{
    /// <summary>Gets the requested locale as received.</summary>
    public string? Locale { get; }
}
