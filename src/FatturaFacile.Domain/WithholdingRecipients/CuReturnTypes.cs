// <copyright file="CuReturnTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.WithholdingRecipients;

/// <summary>The kinds of annual record.</summary>
public static class CuReturnTypes
{
    /// <summary>The Certificazione Unica of an Italian recipient.</summary>
    public const string Cu = "CU";

    /// <summary>The AVS and source tax statement of a Swiss recipient.</summary>
    public const string AvsQst = "AVS_QST";
}
