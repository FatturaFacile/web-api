// <copyright file="PackingStationRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;
using FluentValidation.Results;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// The field rules of a packing station (the Laravel "PackingStationRequest").
/// </summary>
public static partial class PackingStationRules
{
    private const int RegexTimeoutMilliseconds = 100;

    [GeneratedRegex(@"^[A-Za-z0-9.\-]+:\d{2,5}$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, RegexTimeoutMilliseconds)]
    private static partial Regex EndpointPattern { get; }

    /// <summary>
    /// Tells whether a text is a scale endpoint: a host and a port of 2 to 5 digits ("scale.local:4001").
    /// </summary>
    /// <param name="endpoint">The text.</param>
    /// <returns>True when the text is a "host:port" endpoint.</returns>
    public static bool IsEndpoint(string? endpoint) => endpoint is not null && EndpointPattern.IsMatch(endpoint);

    /// <summary>
    /// Checks the fields shared by the create and the update.
    /// </summary>
    /// <param name="failures">Where the failures are added.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the station is being created; the code and the name are then required.</param>
    public static void Check(ICollection<ValidationFailure> failures, IPackingStationBody body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(body);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", body.Code, presence, PackingStation.CodeMaxLength);
        WmsRules.CodeFormat(failures, "code", body.Code);
        ContractRules.Text(failures, "name", body.Name, presence, PackingStation.NameMaxLength);
        ContractRules.OneOf(failures, "scale_mode", body.ScaleMode, Presence.Optional, WmsScaleModes.All);
        ContractRules.Text(failures, "scale_endpoint", body.ScaleEndpoint, Presence.Optional, PackingStation.EndpointMaxLength);
        if (body.ScaleEndpoint.Value is { Length: > 0 and <= PackingStation.EndpointMaxLength } endpoint && !IsEndpoint(endpoint))
        {
            ContractRules.Add(failures, "scale_endpoint", "The scale endpoint field format is invalid.");
        }

        ContractRules.Text(failures, "label_printer_name", body.LabelPrinterName, Presence.Optional, PackingStation.PrinterMaxLength);
        ContractRules.Text(failures, "doc_printer_name", body.DocPrinterName, Presence.Optional, PackingStation.PrinterMaxLength);
    }

}
