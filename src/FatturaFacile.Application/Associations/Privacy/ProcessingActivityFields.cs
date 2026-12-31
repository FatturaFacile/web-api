// <copyright file="ProcessingActivityFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Associations;

namespace FatturaFacile.Application.Associations.Privacy;

/// <summary>The fields of a processing activity as sent: an absent field stays as it is.</summary>
public sealed record ProcessingActivityFields
{
    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the categories of data subjects.</summary>
    public Optional<IReadOnlyList<string>?> DataSubjects { get; init; }

    /// <summary>Gets the categories of data.</summary>
    public Optional<IReadOnlyList<string>?> DataCategories { get; init; }

    /// <summary>Gets whether special categories are processed.</summary>
    public Optional<bool?> SpecialCategories { get; init; }

    /// <summary>Gets the purposes.</summary>
    public Optional<IReadOnlyList<string>?> Purposes { get; init; }

    /// <summary>Gets the legal bases.</summary>
    public Optional<IReadOnlyList<string>?> LegalBases { get; init; }

    /// <summary>Gets how the data are collected.</summary>
    public Optional<IReadOnlyList<string>?> CollectionMethods { get; init; }

    /// <summary>Gets where the data are stored.</summary>
    public Optional<string?> Storage { get; init; }

    /// <summary>Gets the retention period.</summary>
    public Optional<string?> Retention { get; init; }

    /// <summary>Gets the recipients.</summary>
    public Optional<IReadOnlyList<string>?> Recipients { get; init; }

    /// <summary>Gets the transfers outside the European Union.</summary>
    public Optional<string?> TransfersOutsideEu { get; init; }

    /// <summary>Gets the security measures.</summary>
    public Optional<string?> SecurityMeasures { get; init; }

    /// <summary>Gets what happens at the end.</summary>
    public Optional<string?> EndOfProcessing { get; init; }

    /// <summary>Writes the sent fields on an activity.</summary>
    /// <param name="activity">The activity.</param>
    public void ApplyTo(AssociationProcessingActivity activity)
    {
        ArgumentNullException.ThrowIfNull(activity);
        activity.Name = Name.Or(activity.Name)!;
        activity.Description = Description.Or(activity.Description);
        activity.DataSubjects = DataSubjects.Or(activity.DataSubjects);
        activity.DataCategories = DataCategories.Or(activity.DataCategories);
        activity.SpecialCategories = SpecialCategories.Or(activity.SpecialCategories) ?? activity.SpecialCategories;
        activity.Purposes = Purposes.Or(activity.Purposes);
        activity.LegalBases = LegalBases.Or(activity.LegalBases);
        activity.CollectionMethods = CollectionMethods.Or(activity.CollectionMethods);
        activity.Storage = Storage.Or(activity.Storage);
        activity.Retention = Retention.Or(activity.Retention)!;
        activity.Recipients = Recipients.Or(activity.Recipients);
        activity.TransfersOutsideEu = TransfersOutsideEu.Or(activity.TransfersOutsideEu);
        activity.SecurityMeasures = SecurityMeasures.Or(activity.SecurityMeasures);
        activity.EndOfProcessing = EndOfProcessing.Or(activity.EndOfProcessing);
    }
}
