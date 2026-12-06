// <copyright file="SubscriptionLifecycleActions.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// The accepted codes of the Laravel enum behind "SubscriptionLifecycleActions".
/// </summary>
public static class SubscriptionLifecycleActions
{
    /// <summary>
    /// The code "activate".
    /// </summary>
    public const string Activate = "activate";

    /// <summary>
    /// The code "pause".
    /// </summary>
    public const string Pause = "pause";

    /// <summary>
    /// The code "resume".
    /// </summary>
    public const string Resume = "resume";

    /// <summary>
    /// The code "upgrade".
    /// </summary>
    public const string Upgrade = "upgrade";

    /// <summary>
    /// The code "downgrade".
    /// </summary>
    public const string Downgrade = "downgrade";

    /// <summary>
    /// The code "cancel".
    /// </summary>
    public const string Cancel = "cancel";

    /// <summary>
    /// The code "revalue_index".
    /// </summary>
    public const string RevalueIndex = "revalue_index";

    /// <summary>
    /// Gets every accepted code.
    /// </summary>
    public static IReadOnlyList<string> Values { get; } = [Activate, Pause, Resume, Upgrade, Downgrade, Cancel, RevalueIndex];
}
