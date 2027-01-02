// <copyright file="SetTenantDocumentQuotaCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Platform;
using FluentValidation;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Validates <see cref="SetTenantDocumentQuotaCommand"/>.
/// </summary>
public sealed class SetTenantDocumentQuotaCommandValidator : AbstractValidator<SetTenantDocumentQuotaCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SetTenantDocumentQuotaCommandValidator"/> class.
    /// </summary>
    public SetTenantDocumentQuotaCommandValidator()
    {
        _ = RuleFor(c => c.Points.HasValue)
            .Equal(toCompare: true)
            .WithMessage("The document quota points field must be present.")
            .OverridePropertyName("document_quota_points");
        _ = RuleFor(c => c.Points.Value!.Value)
            .InclusiveBetween(0, Tenant.MaxDocumentQuotaPoints)
            .WithMessage("The document quota points field must be between 0 and 99999999.")
            .When(c => c.Points.HasValue && c.Points.Value is not null)
            .OverridePropertyName("document_quota_points");
    }
}
