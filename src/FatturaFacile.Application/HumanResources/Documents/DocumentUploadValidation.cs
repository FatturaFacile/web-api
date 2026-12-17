// <copyright file="DocumentUploadValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Documents;

/// <summary>The input rules of the uploads.</summary>
public static class DocumentUploadValidation
{
    /// <summary>Checks a new document.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    /// <param name="today">Today.</param>
    public static void Check(ICollection<ValidationFailure> failures, UploadEmployeeDocumentCommand command, DateOnly today)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        Upload(failures, command.File);
        ContractRules.OneOf(failures, "document_type", command.DocumentType, Presence.Required, EmployeeDocumentTypes.All);
        ContractRules.Text(failures, "title", command.Title, Presence.Required, 200);
        Order(failures, command.IssueDate, command.ExpiryDate);
        if (command.RetentionUntil.Or(fallback: null) is not { } until)
        {
            return;
        }

        if (until <= today)
        {
            ContractRules.Add(failures, "retention_until", "The retention until field must be a date after today.");
        }
        else if (until < HrDocumentRetention.StatutoryEnd(command.DocumentType.Or(fallback: null), command.IssueDate.Or(fallback: null) ?? today))
        {
            ContractRules.Add(failures, "retention_until", "The retention until field cannot precede the end of the statutory retention period.");
        }
    }

    /// <summary>Checks a new version.</summary>
    /// <param name="failures">The failures collected so far.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, AddDocumentVersionCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        Upload(failures, command.File);
        ContractRules.Text(failures, "title", command.Title, Presence.RequiredWhenSent, 200);
        Order(failures, command.IssueDate, command.ExpiryDate);
    }

    private static void Upload(ICollection<ValidationFailure> failures, EmployeeDocumentUpload? file)
    {
        if (file is null)
        {
            ContractRules.Add(failures, "file", "The file field is required.");
        }
        else if (file.Content.Length > DocumentFileRules.MaxKilobytes * 1024)
        {
            ContractRules.Add(failures, "file", "The file field must not be greater than 20480 kilobytes.");
        }
        else if (DocumentFileRules.ContentTypeOf(file) is null)
        {
            ContractRules.Add(failures, "file", "The file field must be a file of type: pdf, jpg, jpeg, png, doc, docx, odt, txt.");
        }
    }

    private static void Order(ICollection<ValidationFailure> failures, Optional<DateOnly?> issued, Optional<DateOnly?> expires)
    {
        if (issued.Or(fallback: null) is { } first && expires.Or(fallback: null) is { } last && last < first)
        {
            ContractRules.Add(failures, "expiry_date", "The expiry date field must be a date after or equal to issue date.");
        }
    }
}
