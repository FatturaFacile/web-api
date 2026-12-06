// <copyright file="ElectronicSignatureStandards.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "ElectronicSignatureStandards".
/// </summary>
public static class ElectronicSignatureStandards
{
    /// <summary>
    /// The code "eidas_fes".
    /// </summary>
    public const string EidasFes = "eidas_fes";

    /// <summary>
    /// The code "eidas_fea".
    /// </summary>
    public const string EidasFea = "eidas_fea";

    /// <summary>
    /// The code "eidas_feq".
    /// </summary>
    public const string EidasFeq = "eidas_feq";

    /// <summary>
    /// The code "zertes_qes".
    /// </summary>
    public const string ZertesQes = "zertes_qes";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [EidasFes, EidasFea, EidasFeq, ZertesQes];
}
