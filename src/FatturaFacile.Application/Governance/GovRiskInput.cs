// <copyright file="GovRiskInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.Governance;

/// <summary>A risk of the register, on creation or change; the scores are computed.</summary>
public sealed class GovRiskInput
{
    /// <summary>Gets or sets the title.</summary>
    public string? Title
    {
        get;
        set => (field, TitleSent) = (value, true);
    }

    /// <summary>Gets or sets the description.</summary>
    public string? Description
    {
        get;
        set => (field, DescriptionSent) = (value, true);
    }

    /// <summary>Gets or sets the category.</summary>
    public string? Category
    {
        get;
        set => (field, CategorySent) = (value, true);
    }

    /// <summary>Gets or sets the likelihood (1-5).</summary>
    public int? Likelihood
    {
        get;
        set => (field, LikelihoodSent) = (value, true);
    }

    /// <summary>Gets or sets the impact (1-5).</summary>
    public int? Impact
    {
        get;
        set => (field, ImpactSent) = (value, true);
    }

    /// <summary>Gets or sets the residual likelihood.</summary>
    public int? ResidualLikelihood
    {
        get;
        set => (field, ResidualLikelihoodSent) = (value, true);
    }

    /// <summary>Gets or sets the residual impact.</summary>
    public int? ResidualImpact
    {
        get;
        set => (field, ResidualImpactSent) = (value, true);
    }

    /// <summary>Gets or sets the treatment.</summary>
    public string? Treatment
    {
        get;
        set => (field, TreatmentSent) = (value, true);
    }

    /// <summary>Gets or sets the notes of the treatment.</summary>
    public string? TreatmentNotes
    {
        get;
        set => (field, TreatmentNotesSent) = (value, true);
    }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId
    {
        get;
        set => (field, OwnerIdSent) = (value, true);
    }

    /// <summary>Gets or sets the date of the next review.</summary>
    public DateOnly? NextReviewDate
    {
        get;
        set => (field, NextReviewDateSent) = (value, true);
    }

    /// <summary>Gets a value indicating whether the title was sent.</summary>
    [JsonIgnore]
    public bool TitleSent { get; private set; }

    /// <summary>Gets a value indicating whether the description was sent.</summary>
    [JsonIgnore]
    public bool DescriptionSent { get; private set; }

    /// <summary>Gets a value indicating whether the category was sent.</summary>
    [JsonIgnore]
    public bool CategorySent { get; private set; }

    /// <summary>Gets a value indicating whether the likelihood (1-5) was sent.</summary>
    [JsonIgnore]
    public bool LikelihoodSent { get; private set; }

    /// <summary>Gets a value indicating whether the impact (1-5) was sent.</summary>
    [JsonIgnore]
    public bool ImpactSent { get; private set; }

    /// <summary>Gets a value indicating whether the residual likelihood was sent.</summary>
    [JsonIgnore]
    public bool ResidualLikelihoodSent { get; private set; }

    /// <summary>Gets a value indicating whether the residual impact was sent.</summary>
    [JsonIgnore]
    public bool ResidualImpactSent { get; private set; }

    /// <summary>Gets a value indicating whether the treatment was sent.</summary>
    [JsonIgnore]
    public bool TreatmentSent { get; private set; }

    /// <summary>Gets a value indicating whether the notes of the treatment was sent.</summary>
    [JsonIgnore]
    public bool TreatmentNotesSent { get; private set; }

    /// <summary>Gets a value indicating whether the owner was sent.</summary>
    [JsonIgnore]
    public bool OwnerIdSent { get; private set; }

    /// <summary>Gets a value indicating whether the date of the next review was sent.</summary>
    [JsonIgnore]
    public bool NextReviewDateSent { get; private set; }
}
