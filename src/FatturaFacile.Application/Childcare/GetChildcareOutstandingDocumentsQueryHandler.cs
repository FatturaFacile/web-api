// <copyright file="GetChildcareOutstandingDocumentsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Handles <see cref="GetChildcareOutstandingDocumentsQuery"/>.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="children">The children.</param>
/// <param name="requirements">The forms.</param>
/// <param name="documents">The documents.</param>
/// <param name="protector">The field protection.</param>
public sealed class GetChildcareOutstandingDocumentsQueryHandler(
    ChildcareAccessGate gate,
    IRepository<ChildcareChild> children,
    IRepository<ChildcareDocumentRequirement> requirements,
    IRepository<ChildcareChildDocument> documents,
    ISecretProtector protector)
    : IRequestHandler<GetChildcareOutstandingDocumentsQuery, ChildcareOutstandingDocumentsDto>
{
    /// <inheritdoc/>
    public Task<ChildcareOutstandingDocumentsDto> Handle(GetChildcareOutstandingDocumentsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static bool Completes(ChildcareDocumentRequirement requirement, ChildcareChildDocument document) =>
        string.Equals(document.Status, ChildcareDocumentStatuses.SignedByGuardian, StringComparison.Ordinal)
        || (!requirement.RequiresSignature && string.Equals(document.Status, ChildcareDocumentStatuses.Returned, StringComparison.Ordinal));

    private async Task<ChildcareOutstandingDocumentsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var mandatory = (await requirements.ListAsync(r => r.IsMandatory, cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();
        var answered = (await documents.ListAsync(d => d.RequirementId != null, cancellationToken).ConfigureAwait(false)).ToLookup(d => d.ChildId);
        var active = await children.ListAsync(c => c.Status == ChildcareChildStatuses.Active, cancellationToken).ConfigureAwait(false);
        List<ChildcareOutstandingChildDto> rows = [];
        foreach (var child in active.OrderBy(c => c.ReferenceCode, StringComparer.Ordinal))
        {
            var missing = mandatory
                .Where(r => !answered[child.Id].Any(d => d.RequirementId == r.Id && Completes(r, d)))
                .Select(r => new ChildcareMissingFormDto(r.Id, r.Name))
                .ToList();
            if (missing.Count > 0)
            {
                var name = $"{protector.Unprotect(child.LastNameProtected)} {protector.Unprotect(child.FirstNameProtected)}";
                rows.Add(new ChildcareOutstandingChildDto(child.Id, child.ReferenceCode, name, missing));
            }
        }

        return new ChildcareOutstandingDocumentsDto(rows, rows.Sum(r => r.Missing.Count));
    }
}
