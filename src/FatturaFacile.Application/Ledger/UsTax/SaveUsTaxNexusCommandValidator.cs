// <copyright file="SaveUsTaxNexusCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.UsTax;

/// <summary>
/// Validates <see cref="SaveUsTaxNexusCommand"/> (Laravel "UsTaxController@storeNexus" and "updateNexus"): on creation the state (two
/// letters), the type and the start day are required and the end day is not before the start day; the registration number has at
/// most 60 characters and the thresholds are not negative. On an update the periods are compared with the stored nexus by the
/// handler.
/// </summary>
public sealed class SaveUsTaxNexusCommandValidator : AbstractValidator<SaveUsTaxNexusCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SaveUsTaxNexusCommandValidator"/> class.
    /// </summary>
    public SaveUsTaxNexusCommandValidator()
    {
        _ = When(c => c.Id is null, () =>
            RuleFor(c => c.State.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The state field is required.")
                .StateCode()
                .OverridePropertyName("state"));
        _ = When(c => c.Id is null || c.NexusType.HasValue, () =>
            RuleFor(c => c.NexusType.Value)
                .Cascade(CascadeMode.Stop)
                .NotEmpty()
                .WithMessage("The nexus type field is required.")
                .Must(UsTaxVocabulary.IsNexusType)
                .WithMessage("The selected nexus type is invalid.")
                .OverridePropertyName("nexus_type"));
        _ = When(c => c.Id is null || c.EstablishedOn.HasValue, () =>
            RuleFor(c => c.EstablishedOn.Value)
                .NotNull()
                .WithMessage("The established on field is required.")
                .OverridePropertyName("established_on"));
        _ = When(c => c.Id is null, () =>
            RuleFor(c => c.EndedOn.Value)
                .Must((command, end) => end is null || command.EstablishedOn.Value is not { } start || end >= start)
                .WithMessage("The ended on field must be a date after or equal to established on.")
                .OverridePropertyName("ended_on"));
        _ = RuleFor(c => c.RegistrationNumber.Value).AtMost(UsTaxNexus.RegistrationNumberMaxLength, "registration number").OverridePropertyName("registration_number");
        _ = RuleFor(c => c.SalesThreshold.Value)
            .GreaterThanOrEqualTo(0m)
            .When(c => c.SalesThreshold.Value is not null)
            .WithMessage("The sales threshold field must be at least 0.")
            .OverridePropertyName("sales_threshold");
        _ = RuleFor(c => c.TransactionsThreshold.Value)
            .GreaterThanOrEqualTo(0)
            .When(c => c.TransactionsThreshold.Value is not null)
            .WithMessage("The transactions threshold field must be at least 0.")
            .OverridePropertyName("transactions_threshold");
    }
}
