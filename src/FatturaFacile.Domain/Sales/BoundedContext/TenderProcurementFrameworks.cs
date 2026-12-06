// <copyright file="TenderProcurementFrameworks.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "TenderProcurementFrameworks".
/// </summary>
public static class TenderProcurementFrameworks
{
    /// <summary>
    /// The code "simap_ch_lapub".
    /// </summary>
    public const string SimapChLapub = "simap_ch_lapub";

    /// <summary>
    /// The code "anac_mepa_dlgs36_2023".
    /// </summary>
    public const string AnacMepaDlgs362023 = "anac_mepa_dlgs36_2023";

    /// <summary>
    /// The code "private_rfp".
    /// </summary>
    public const string PrivateRfp = "private_rfp";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [SimapChLapub, AnacMepaDlgs362023, PrivateRfp];
}
