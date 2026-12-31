// <copyright file="IntercompanyLog.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The log messages of the intercompany packages.
/// </summary>
internal static partial class IntercompanyLog
{
    [LoggerMessage(Level = LogLevel.Information, Message = "Consolidated package {PackageId} of run {RunId} generated under {Standard}.")]
    public static partial void PackageGenerated(ILogger logger, Guid packageId, Guid runId, string standard);
}
