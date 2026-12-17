// <copyright file="AddDocumentVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>Uploads a new version of a contract, amendment or payslip.</summary>
public sealed record AddDocumentVersionCommand : ICommand<EmployeeDocumentDto>, ITransactionalRequest
{
    /// <summary>Gets the current version.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the file.</summary>
    public EmployeeDocumentUpload? File { get; init; }

    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the day of issue.</summary>
    public Optional<DateOnly?> IssueDate { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ExpiryDate { get; init; }
}
