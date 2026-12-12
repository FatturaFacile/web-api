// <copyright file="ScannerProfileTermsReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ScannerProfiles;

/// <summary>
/// Builds the terms of a scanner profile from a validated form.
/// </summary>
public static class ScannerProfileTermsReader
{
    /// <summary>Reads the terms of a new profile, filling what the form leaves out with the defaults.</summary>
    /// <param name="body">The validated form.</param>
    /// <returns>The terms.</returns>
    public static ScannerProfileTerms ForCreate(IScannerProfileBody body)
    {
        ArgumentNullException.ThrowIfNull(body);
        return new ScannerProfileTerms
        {
            Code = body.Code.Value!,
            Name = body.Name.Value!,
            VendorDriver = body.VendorDriver.Value!,
            Description = body.Description.Value,
            ConfigJson = WmsJsonText.FromObject(body.Config.Value),
            SymbologiesJson = WmsJsonText.FromList(body.Symbologies.Value),
            FeedbackRulesJson = WmsJsonText.FromObject(body.FeedbackRules.Value),
            WedgeJson = WmsJsonText.FromObject(body.Wedge.Value),
            ConflictPolicy = body.ConflictPolicy.Value,
            IsDefault = body.IsDefault.Value ?? false,
            IsActive = body.IsActive.Value ?? true,
        };
    }

    /// <summary>Reads the terms of a changed profile: a field that was not sent keeps its value.</summary>
    /// <param name="profile">The profile.</param>
    /// <param name="body">The validated form.</param>
    /// <returns>The terms.</returns>
    public static ScannerProfileTerms ForUpdate(ScannerProfile profile, IScannerProfileBody body)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentNullException.ThrowIfNull(body);
        return new ScannerProfileTerms
        {
            Code = body.Code.Value ?? profile.Code,
            Name = body.Name.Value ?? profile.Name,
            VendorDriver = body.VendorDriver.Value ?? profile.VendorDriver,
            Description = body.Description.HasValue ? body.Description.Value : profile.Description,
            ConfigJson = body.Config.HasValue ? WmsJsonText.FromObject(body.Config.Value) : profile.ConfigJson,
            SymbologiesJson = body.Symbologies.HasValue ? WmsJsonText.FromList(body.Symbologies.Value) : profile.SymbologiesJson,
            FeedbackRulesJson = body.FeedbackRules.HasValue ? WmsJsonText.FromObject(body.FeedbackRules.Value) : profile.FeedbackRulesJson,
            WedgeJson = body.Wedge.HasValue ? WmsJsonText.FromObject(body.Wedge.Value) : profile.WedgeJson,
            ConflictPolicy = body.ConflictPolicy.HasValue ? body.ConflictPolicy.Value : profile.ConflictPolicy,
            IsDefault = body.IsDefault.Value ?? profile.IsDefault,
            IsActive = body.IsActive.Value ?? profile.IsActive,
        };
    }
}
