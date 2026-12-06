// <copyright file="SaveUnitOfMeasureCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.Units;

/// <summary>
/// Validates <see cref="SaveUnitOfMeasureCommand"/>: the code is required on creation, at most 10 characters and
/// unique among the units of the tenant; the name is required on creation and at most 50 characters.
/// </summary>
public sealed class SaveUnitOfMeasureCommandValidator : AbstractValidator<SaveUnitOfMeasureCommand>
{
    private readonly IRepository<UnitOfMeasure> _units;
    private readonly ITenantProvider _tenants;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUnitOfMeasureCommandValidator"/> class.
    /// </summary>
    /// <param name="units">The unit repository.</param>
    /// <param name="tenants">The tenant provider.</param>
    public SaveUnitOfMeasureCommandValidator(IRepository<UnitOfMeasure> units, ITenantProvider tenants)
    {
        _units = units;
        _tenants = tenants;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .NotEmpty()
                .MaximumLength(UnitOfMeasure.CodeMaxLength)
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value).NotEmpty().MaximumLength(UnitOfMeasure.NameMaxLength).OverridePropertyName("name"));
    }

    private async Task<bool> IsCodeAvailableAsync(SaveUnitOfMeasureCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var tenant = _tenants.TenantId;
        var ignore = command.Id;
        return !await _units.AnyAsync(u => u.TenantId == tenant && u.Code == code && u.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
