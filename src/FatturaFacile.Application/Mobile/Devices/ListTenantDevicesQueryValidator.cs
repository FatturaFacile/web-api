// <copyright file="ListTenantDevicesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Mobile.Devices;

/// <summary>
/// Validates <see cref="ListTenantDevicesQuery"/>: a user filter that is not an identifier is reported instead of ignored.
/// </summary>
public sealed class ListTenantDevicesQueryValidator : AbstractValidator<ListTenantDevicesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListTenantDevicesQueryValidator"/> class.</summary>
    public ListTenantDevicesQueryValidator()
    {
        _ = RuleFor(q => q.UserId)
            .Must(value => Guid.TryParse(value, out _))
            .WithMessage("The user id field must be a valid UUID.")
            .When(q => !string.IsNullOrWhiteSpace(q.UserId))
            .OverridePropertyName("user_id");
    }
}
