// <copyright file="ListComplianceDocumentsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>Validates <see cref="ListComplianceDocumentsQuery"/>.</summary>
public sealed class ListComplianceDocumentsQueryValidator : AbstractValidator<ListComplianceDocumentsQuery>
{
    private static readonly string[] Statuses = ["PENDING_REVIEW", "APPROVED", "REJECTED", "EXPIRED", "SUPERSEDED"];

    /// <summary>Initializes a new instance of the <see cref="ListComplianceDocumentsQueryValidator"/> class.</summary>
    public ListComplianceDocumentsQueryValidator()
    {
        _ = RuleFor(c => c.VerificationStatus).Must(v => v is null || Statuses.Contains(v, StringComparer.Ordinal));
        _ = RuleFor(c => c.Criticality).Must(v => v is null || SupplierPortalVocabulary.IsOneOf(v, SupplierDocumentCatalogue.Blocking, SupplierDocumentCatalogue.Warning));
        _ = RuleFor(c => c.ExpiringWithinDays).InclusiveBetween(0, 3650);
    }
}
