// <copyright file="OmniMessageCategories.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.OmnichannelMessaging;

/// <summary>The message categories.</summary>
public static class OmniMessageCategories
{
    /// <summary>Transactional.</summary>
    public const string Utility = "utility";

    /// <summary>Verification codes.</summary>
    public const string Authentication = "authentication";

    /// <summary>Marketing, which needs an opt-in.</summary>
    public const string Marketing = "marketing";

    /// <summary>Gets every category.</summary>
    public static IReadOnlyList<string> All { get; } = [Utility, Authentication, Marketing];
}
