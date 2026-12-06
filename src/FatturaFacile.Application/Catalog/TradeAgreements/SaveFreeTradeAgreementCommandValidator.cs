// <copyright file="SaveFreeTradeAgreementCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Catalog.TradeAgreements;

/// <summary>
/// Validates <see cref="SaveFreeTradeAgreementCommand"/> with the rules of Laravel "StoreFreeTradeAgreementRequest".
/// </summary>
public sealed class SaveFreeTradeAgreementCommandValidator : AbstractValidator<SaveFreeTradeAgreementCommand>
{
    private readonly IRepository<FreeTradeAgreement> _agreements;

    /// <summary>
    /// Initializes a new instance of the <see cref="SaveFreeTradeAgreementCommandValidator"/> class.
    /// </summary>
    /// <param name="agreements">The agreement repository.</param>
    public SaveFreeTradeAgreementCommandValidator(IRepository<FreeTradeAgreement> agreements)
    {
        _agreements = agreements;

        _ = When(c => c.Id is null || c.Code.HasValue, () =>
            RuleFor(c => c.Code.Value)
                .NotEmpty()
                .MaximumLength(FreeTradeAgreement.CodeMaxLength)
                .MustAsync(IsCodeAvailableAsync)
                .WithMessage("The code has already been taken.")
                .OverridePropertyName("code"));

        RequireMap(c => c.Name, "name");
        RequireMap(c => c.DeclarationTemplates, "declaration_templates");
        RequireMap(c => c.DeclarationTemplatesNoAuth, "declaration_templates_no_auth");

        _ = When(c => c.Id is null || c.PartnerCountries.HasValue, () =>
            RuleFor(c => c.PartnerCountries.Value)
                .Custom((countries, context) => ValidateCountries(countries, context)));

        _ = When(c => c.Id is null || c.ProofTypes.HasValue, () =>
            RuleFor(c => c.ProofTypes.Value)
                .Custom((proofs, context) => ValidateProofTypes(proofs, context)));

        _ = When(c => c.ValueThresholdEur.Value is not null, () =>
            RuleFor(c => c.ValueThresholdEur.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("value_threshold_eur"));

        _ = When(c => c.ValueThresholdChf.Value is not null, () =>
            RuleFor(c => c.ValueThresholdChf.Value).GreaterThanOrEqualTo(0m).OverridePropertyName("value_threshold_chf"));

        _ = When(c => c.SupportsApprovedExporter.HasValue, () =>
            RuleFor(c => c.SupportsApprovedExporter.Value)
                .NotNull()
                .WithMessage("The supports approved exporter field must be true or false.")
                .OverridePropertyName("supports_approved_exporter"));

        _ = When(c => c.SupportsRex.HasValue, () =>
            RuleFor(c => c.SupportsRex.Value)
                .NotNull()
                .WithMessage("The supports rex field must be true or false.")
                .OverridePropertyName("supports_rex"));

        _ = When(c => c.IsActive.HasValue, () =>
            RuleFor(c => c.IsActive.Value)
                .NotNull()
                .WithMessage("The is active field must be true or false.")
                .OverridePropertyName("is_active"));
    }

    private static void ValidateCountries(IReadOnlyList<string>? countries, ValidationContext<SaveFreeTradeAgreementCommand> context)
    {
        if (countries is null)
        {
            context.AddFailure("partner_countries", "The partner countries field is required.");
            return;
        }

        if (countries.Count < FreeTradeAgreement.MinPartnerCountries)
        {
            context.AddFailure("partner_countries", $"The partner countries field must have at least {FreeTradeAgreement.MinPartnerCountries} items.");
        }

        for (var index = 0; index < countries.Count; index++)
        {
            if (countries[index] is not { Length: 2 } code || !code.All(char.IsAsciiLetterUpper))
            {
                var key = "partner_countries." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, $"The {key} field format is invalid.");
            }
        }
    }

    private static void ValidateProofTypes(IReadOnlyList<string>? proofs, ValidationContext<SaveFreeTradeAgreementCommand> context)
    {
        if (proofs is not { Count: > 0 })
        {
            context.AddFailure("proof_types", "The proof types field is required.");
            return;
        }

        for (var index = 0; index < proofs.Count; index++)
        {
            if (proofs[index].Length > FreeTradeAgreement.ProofTypeMaxLength)
            {
                var key = "proof_types." + index.ToString(CultureInfo.InvariantCulture);
                context.AddFailure(key, $"The {key} field must not be greater than {FreeTradeAgreement.ProofTypeMaxLength} characters.");
            }
        }
    }

    private void RequireMap(Func<SaveFreeTradeAgreementCommand, Optional<IReadOnlyDictionary<string, string?>?>> accessor, string name)
    {
        _ = When(c => c.Id is null || accessor(c).HasValue, () =>
            RuleFor(c => accessor(c).Value)
                .Must(map => map is { Count: > 0 })
                .WithMessage($"The {name.Replace('_', ' ')} field is required.")
                .OverridePropertyName(name));
    }

    private async Task<bool> IsCodeAvailableAsync(SaveFreeTradeAgreementCommand command, string? code, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(code))
        {
            return true;
        }

        var ignore = command.Id;
        return !await _agreements.AnyAsync(a => a.Code == code && a.Id != ignore, cancellationToken).ConfigureAwait(false);
    }
}
