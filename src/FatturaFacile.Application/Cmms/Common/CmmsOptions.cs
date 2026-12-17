// <copyright file="CmmsOptions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Cmms.Common;

/// <summary>The settings of the CMMS module.</summary>
public sealed class CmmsOptions
{
    /// <summary>The configuration section.</summary>
    public const string SectionName = "Cmms";

    /// <summary>Gets or sets the hourly cost of labour when the technician has no cost rate of its own.</summary>
    public decimal DefaultHourlyLaborRate { get; set; }
}
