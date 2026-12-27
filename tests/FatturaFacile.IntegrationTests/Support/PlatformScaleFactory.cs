// <copyright file="PlatformScaleFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>The API with the task worker off (tests run it themselves) and temporary files.</summary>
public sealed class PlatformScaleFactory : ApiFactory
{
    /// <inheritdoc/>
    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["PlatformScalability:Worker:Enabled"] = "false";
        settings["PlatformScalability:MaxSyncRows"] = "3";
        settings["PlatformScalability:MaxQueuedTasks"] = "4";
        settings["DataExport:Storage:Directory"] = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-platform-tasks", Guid.NewGuid().ToString("N"));
    }
}
