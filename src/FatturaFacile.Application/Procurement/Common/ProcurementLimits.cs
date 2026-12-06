// <copyright file="ProcurementLimits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Common;

/// <summary>
/// The length and range limits shared by the procurement requests.
/// </summary>
public static class ProcurementLimits
{
    /// <summary>
    /// The maximum length of the comments and notes of a request.
    /// </summary>
    public const int CommentsMaxLength = 2000;

    /// <summary>
    /// The highest percentage.
    /// </summary>
    public const decimal MaxPercent = 100m;
}
