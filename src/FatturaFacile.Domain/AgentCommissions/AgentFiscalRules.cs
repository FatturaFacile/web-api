// <copyright file="AgentFiscalRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// The classification of an agent for the Italian contributions (Laravel "FiscalEngine::mandateOf" and "isItalianRegime").
/// </summary>
public static class AgentFiscalRules
{
    /// <summary>Gets the Enasarco mandate of an agent: the one its type implies, else the one of the profile, else multi.</summary>
    /// <param name="profile">The agent profile.</param>
    /// <returns>The mandate, one of <see cref="EnasarcoMandates"/>.</returns>
    public static string MandateOf(AgentProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return profile.AgentType switch
        {
            AgentTypes.SingleMandate => EnasarcoMandates.SingleMandate,
            AgentTypes.MultiMandate => EnasarcoMandates.Multi,
            _ => profile.EnasarcoMandate ?? EnasarcoMandates.Multi,
        };
    }

    /// <summary>Tells whether the agent is under the Italian regime (Enasarco or AEC), so that Enasarco and FIRR apply.</summary>
    /// <param name="profile">The agent profile.</param>
    /// <returns><see langword="true"/> for the Enasarco and AEC regimes.</returns>
    public static bool IsItalianRegime(AgentProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return string.Equals(profile.FiscalRegime, FiscalRegimes.Enasarco, StringComparison.Ordinal)
            || string.Equals(profile.FiscalRegime, FiscalRegimes.Aec, StringComparison.Ordinal);
    }
}
