// <copyright file="UploadEmployeeDocumentCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Adds a document to the personnel file.</summary>
public sealed record UploadEmployeeDocumentCommand : ICommand<EmployeeDocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the file.</summary>
    public EmployeeDocumentUpload? File { get; init; }

    /// <summary>Gets the kind of document.</summary>
    public Optional<string?> DocumentType { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public Optional<DateOnly?> IssueDate { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ExpiryDate { get; init; }

    /// <summary>Gets the day until which the file is kept.</summary>
    public Optional<DateOnly?> RetentionUntil { get; init; }

    /// <summary>Gets a value indicating whether the file holds health data.</summary>
    public Optional<bool?> ContainsHealthData { get; init; }

    /// <summary>Gets a value indicating whether the file is confidential.</summary>
    public Optional<bool?> IsConfidential { get; init; }

    /// <summary>Gets a value indicating whether the employee may see the file.</summary>
    public Optional<bool?> VisibleToEmployee { get; init; }
}
