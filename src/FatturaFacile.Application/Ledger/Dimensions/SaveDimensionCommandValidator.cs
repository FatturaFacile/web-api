// <copyright file="SaveDimensionCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Dimensions;

/// <summary>
/// Validates <see cref="SaveDimensionCommand"/> with the rules of Laravel "StoreDimensionRequest": the code is unique among the live
/// centers of the same kind in the tenant.
/// </summary>
public sealed class SaveDimensionCommandValidator : AbstractValidator<SaveDimensionCommand>
{
    private readonly IRepository<CostCenter> _costCenters;
    private readonly IRepository<ProfitCenter> _profitCenters;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveDimensionCommandValidator"/> class.
    /// </summary>
    /// <param name="costCenters">The cost center repository.</param>
    /// <param name="profitCenters">The profit center repository.</param>
    public SaveDimensionCommandValidator(IRepository<CostCenter> costCenters, IRepository<ProfitCenter> profitCenters)
    {
        _costCenters = costCenters;
        _profitCenters = profitCenters;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The code field is required.")
                .MaximumLength(DimensionRules.CodeMaxLength)
                .WithMessage("The code field must not be greater than 50 characters.")
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));
        _ = When(c => c.Id is null || c.Name.HasValue, () =>
            RuleFor(c => c.Name.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The name field is required.")
                .MaximumLength(DimensionRules.NameMaxLength)
                .WithMessage("The name field must not be greater than 255 characters.")
                .OverridePropertyName("name"));
        _ = When(c => c.IsActive.HasValue && c.IsActive.Value is null, () =>
            RuleFor(c => c.IsActive.Value)
                .Must(_ => false)
                .WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));
    }

    private async Task<bool> IsCodeAvailableAsync(SaveDimensionCommand command, string? code, CancellationToken cancellationToken)
    {
        var trimmed = code!.Trim();
        var ignore = command.Id;
        return command.Kind == DimensionKind.CostCenter
            ? !await _costCenters.AnyAsync(c => c.Code == trimmed && c.Id != ignore, cancellationToken).ConfigureAwait(false)
            : !await _profitCenters.AnyAsync(c => c.Code == trimmed && c.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
