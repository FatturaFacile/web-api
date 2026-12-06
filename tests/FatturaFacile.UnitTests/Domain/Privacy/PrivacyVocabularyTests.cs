// <copyright file="PrivacyVocabularyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Privacy;

namespace FatturaFacile.UnitTests.Domain.Privacy;

public sealed class PrivacyVocabularyTests
{
    [Fact]
    public void EveryVocabulary_AcceptsItsValuesAndRefusesOthers()
    {
        (IReadOnlyList<string> All, Func<string?, bool> IsValid)[] vocabularies =
        [
            (BreachJurisdictions.All, BreachJurisdictions.IsValid),
            (BreachSeverities.All, BreachSeverities.IsValid),
            (BreachRisks.All, BreachRisks.IsValid),
            (BreachStatuses.All, BreachStatuses.IsValid),
            (DsarSubjectTypes.All, DsarSubjectTypes.IsValid),
            (DsarRequestTypes.All, DsarRequestTypes.IsValid),
            (DsarStatuses.All, DsarStatuses.IsValid),
            (ConsentProofChannels.All, ConsentProofChannels.IsValid),
            (RetentionExpiryActions.All, RetentionExpiryActions.IsValid),
            (RopaLegalBases.All, RopaLegalBases.IsValid),
        ];

        foreach (var (all, isValid) in vocabularies)
        {
            Assert.NotEmpty(all);
            Assert.All(all, value => Assert.True(isValid(value)));
            Assert.False(isValid("unknown"));
            Assert.False(isValid(null));
            Assert.False(isValid(all[0].ToUpperInvariant()));
        }
    }

    [Theory]
    [InlineData(DsarStatuses.Open, false)]
    [InlineData(DsarStatuses.IdentityVerified, false)]
    [InlineData(DsarStatuses.InProgress, false)]
    [InlineData(DsarStatuses.Completed, true)]
    [InlineData(DsarStatuses.PartiallyRefusedFiscalRetention, true)]
    [InlineData(DsarStatuses.Rejected, true)]
    [InlineData(null, false)]
    public void DsarStatuses_IsClosed_TellsTheFinalStates(string? status, bool closed) =>
        Assert.Equal(closed, DsarStatuses.IsClosed(status));
}
