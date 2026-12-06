// <copyright file="SavePaymentTermCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Validates <see cref="SavePaymentTermCommand"/> with the rules of Laravel "StorePaymentTermRequest".
/// </summary>
public sealed class SavePaymentTermCommandValidator : AbstractValidator<SavePaymentTermCommand>
{
    private readonly IRepository<PaymentTerm> _terms;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SavePaymentTermCommandValidator"/> class.
    /// </summary>
    /// <param name="terms">The payment term repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SavePaymentTermCommandValidator(IRepository<PaymentTerm> terms, ITenantProvider tenants)
    {
        _terms = terms;
        _tenants = tenants;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .NotEmpty()
                .MaximumLength(PaymentTerm.CodeMaxLength)
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(PaymentTerm.NameMaxLength).OverridePropertyName("name"));

        _ = When(c => c.Days.Value is not null, () =>
            RuleFor(c => c.Days.Value)
                .InclusiveBetween(0, PaymentTerm.MaxDays)
                .OverridePropertyName("days"));

        _ = When(c => c.DiscountPercent.Value is not null || c.DiscountDays.Value is not null, () =>
        {
            _ = RuleFor(c => c.DiscountPercent.Value)
                .NotNull()
                .WithMessage("The discount percent field is required when discount days is present.")
                .When(c => c.DiscountDays.Value is not null)
                .Must(percent => percent is null or (> 0 and <= 100))
                .WithMessage("The discount percent field must be greater than 0 and at most 100.")
                .OverridePropertyName("discount_percent");
            _ = RuleFor(c => c.DiscountDays.Value)
                .NotNull()
                .WithMessage("The discount days field is required when discount percent is present.")
                .When(c => c.DiscountPercent.Value is not null)
                .Must(days => days is null or >= 0)
                .WithMessage("The discount days field must be at least 0.")
                .OverridePropertyName("discount_days");
        });

        _ = When(c => c.SdiTermsCode.Value is not null, () =>
            RuleFor(c => c.SdiTermsCode.Value)
                .Must(SdiPaymentTermsCodes.IsValid)
                .WithMessage("The selected sdi terms code is invalid.")
                .OverridePropertyName("sdi_terms_code"));

        _ = When(c => c.Installments.Value is not null, () =>
            RuleFor(c => c.Installments.Value)
                .Custom((installments, context) => ValidateInstallments(installments!, context)));
    }

    private static void ValidateInstallments(IReadOnlyList<PaymentTermInstallmentInput> installments, ValidationContext<SavePaymentTermCommand> context)
    {
        for (var index = 0; index < installments.Count; index++)
        {
            var key = "installments." + index.ToString(CultureInfo.InvariantCulture);
            var installment = installments[index];
            if (installment.Percent is null)
            {
                context.AddFailure(key + ".percent", $"The {key}.percent field is required.");
            }
            else if (installment.Percent is <= 0 or > 100)
            {
                context.AddFailure(key + ".percent", $"The {key}.percent field must be greater than 0 and at most 100.");
            }

            if (installment.Days is null)
            {
                context.AddFailure(key + ".days", $"The {key}.days field is required.");
            }
            else if (installment.Days is < 0 or > PaymentTerm.MaxDays)
            {
                context.AddFailure(key + ".days", $"The {key}.days field must be between 0 and 365.");
            }
        }
    }

    private async Task<bool> IsCodeAvailableAsync(SavePaymentTermCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _terms.AnyAsync(t => t.TenantId == tenant && t.Code == code && t.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
