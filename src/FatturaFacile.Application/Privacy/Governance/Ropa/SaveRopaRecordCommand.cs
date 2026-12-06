// <copyright file="SaveRopaRecordCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Privacy.Governance.Ropa;

/// <summary>
/// Creates or updates a processing activity ("POST /api/v1/privacy/ropa", "PUT /api/v1/privacy/ropa/{id}"). On creation the
/// code, name, purpose, legal basis and retention period are required; on update every field is optional (Laravel
/// "sometimes").
/// </summary>
public sealed record SaveRopaRecordCommand : ICommand<RopaRecordDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the activity to update, or <see langword="null"/> to create one.
    /// </summary>
    public Guid? Id { get; init; }

    /// <summary>
    /// Gets the activity code, unique within the tenant.
    /// </summary>
    public Optional<string?> ActivityCode { get; init; }

    /// <summary>
    /// Gets the activity name.
    /// </summary>
    public Optional<string?> ActivityName { get; init; }

    /// <summary>
    /// Gets the purpose of the processing.
    /// </summary>
    public Optional<string?> Purpose { get; init; }

    /// <summary>
    /// Gets the legal basis.
    /// </summary>
    public Optional<string?> LegalBasis { get; init; }

    /// <summary>
    /// Gets the categories of data subjects.
    /// </summary>
    public Optional<IReadOnlyList<string>?> DataSubjectCategories { get; init; }

    /// <summary>
    /// Gets the categories of personal data.
    /// </summary>
    public Optional<IReadOnlyList<string>?> PersonalDataCategories { get; init; }

    /// <summary>
    /// Gets the categories of recipients.
    /// </summary>
    public Optional<IReadOnlyList<string>?> RecipientCategories { get; init; }

    /// <summary>
    /// Gets the transfers to other countries.
    /// </summary>
    public Optional<IReadOnlyList<RopaCrossBorderTransferInput>?> CrossBorderTransfers { get; init; }

    /// <summary>
    /// Gets the technical and organizational measures.
    /// </summary>
    public Optional<IReadOnlyList<string>?> TechnicalOrganizationalMeasures { get; init; }

    /// <summary>
    /// Gets the retention period, in months.
    /// </summary>
    public Optional<int?> RetentionPeriodMonths { get; init; }

    /// <summary>
    /// Gets the legal reference of the retention period.
    /// </summary>
    public Optional<string?> RetentionLegalReference { get; init; }

    /// <summary>
    /// Gets a value indicating whether the activity is active.
    /// </summary>
    public Optional<bool?> IsActive { get; init; }
}
