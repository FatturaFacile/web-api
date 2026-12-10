// <copyright file="SystemApiFactory.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A host with a private backup directory, a retention of two backups and one safety snapshot, and no limit on the sensitive system
/// routes.
/// </summary>
public class SystemApiFactory : ApiFactory
{
    public string BackupDirectory { get; } = Path.Combine(Path.GetTempPath(), "fatturafacile-tests-backups", Guid.NewGuid().ToString("N"));

    protected override void ConfigureSettings(IDictionary<string, string?> settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        settings["Backup:Directory"] = BackupDirectory;
        settings["Backup:Retention"] = "2";
        settings["Backup:SafetyRetention"] = "1";
        settings["RateLimiting:SensitiveSystemPermitsPerMinute"] = "100000";
    }
}
