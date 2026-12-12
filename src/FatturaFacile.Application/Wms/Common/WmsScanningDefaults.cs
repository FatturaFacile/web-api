// <copyright file="WmsScanningDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Wms.Common;

/// <summary>
/// The defaults of the mobile scanning module (Laravel "config/wms_scanning.php").
/// </summary>
public static class WmsScanningDefaults
{
    /// <summary>The minutes without a heartbeat after which a device is shown offline.</summary>
    public const int HeartbeatStaleMinutes = 5;

    /// <summary>The Android package of the scanning app the provisioning profiles target.</summary>
    public const string ApplicationPackage = "ch.fatturafacile.wms";

    /// <summary>The action of the broadcast the vendor scanner services send to the app.</summary>
    public const string IntentAction = "ch.fatturafacile.wms.SCAN";

    /// <summary>The category of the broadcast the vendor scanner services send to the app.</summary>
    public const string IntentCategory = "android.intent.category.DEFAULT";
}
