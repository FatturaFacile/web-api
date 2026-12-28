// <copyright file="ListPublicInvoicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;
using FluentValidation;

namespace FatturaFacile.Application.Integrations.PublicApi;

/// <summary>Validates <see cref="ListPublicInvoicesQuery"/>.</summary>
public sealed class ListPublicInvoicesQueryValidator : AbstractValidator<ListPublicInvoicesQuery>
{
    private const int NumberMaxLength = 100;

    private static readonly string[] Statuses = [InvoiceStatuses.Draft, InvoiceStatuses.Posted, "cancelled"];
    private static readonly string[] Types = [InvoiceTypes.Standard, InvoiceTypes.CreditNote, InvoiceTypes.Proforma];
    private static readonly string[] PaymentStatuses = [InvoiceStatuses.Unpaid, "partial", InvoiceStatuses.Paid];

    /// <summary>Initializes a new instance of the <see cref="ListPublicInvoicesQueryValidator"/> class.</summary>
    public ListPublicInvoicesQueryValidator()
    {
        _ = RuleFor(q => q.Status).Must(v => v is null || Statuses.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected status is invalid.").OverridePropertyName("status");
        _ = RuleFor(q => q.InvoiceType).Must(v => v is null || Types.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected invoice type is invalid.").OverridePropertyName("invoice_type");
        _ = RuleFor(q => q.PaymentStatus).Must(v => v is null || PaymentStatuses.Contains(v, StringComparer.Ordinal))
            .WithMessage("The selected payment status is invalid.").OverridePropertyName("payment_status");
        _ = RuleFor(q => q.Number).MaximumLength(NumberMaxLength).WithMessage("The number field is too long.").OverridePropertyName("number");
        _ = RuleFor(q => q.Page).Must(v => v is null or >= 1).WithMessage("The page field must be at least 1.").OverridePropertyName("page");
        _ = RuleFor(q => q.PerPage).Must(v => v is null or (>= 1 and <= 200))
            .WithMessage("The per page field must be between 1 and 200.").OverridePropertyName("per_page");
    }
}
