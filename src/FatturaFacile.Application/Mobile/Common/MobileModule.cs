// <copyright file="MobileModule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Common;

/// <summary>
/// The access modules of the mobile app: every member uses the app, the abilities "manage-mobile-devices" and "manage-payslips" of
/// the Laravel gate are the modules of the administrators.
/// </summary>
public static class MobileModule
{
    /// <summary>The app of every member: the own devices, the approvals, the documents.</summary>
    public const string Name = "mobile";

    /// <summary>The administration of the devices of the company (Laravel ability "manage-mobile-devices").</summary>
    public const string DevicesAdmin = "mobile_devices_admin";

    /// <summary>The publication of payslips and tax documents (Laravel ability "manage-payslips").</summary>
    public const string PayslipsAdmin = "mobile_payslips_admin";
}
