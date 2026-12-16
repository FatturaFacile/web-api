// <copyright file="DunningNoticeKinds.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>The kinds of dunning notice.</summary>
public static class DunningNoticeKinds
{
    /// <summary>A reminder of a policy level.</summary>
    public const string Reminder = "reminder";

    /// <summary>The Italian formal notice of default (messa in mora).</summary>
    public const string MessaInMora = "messa_in_mora";
}
