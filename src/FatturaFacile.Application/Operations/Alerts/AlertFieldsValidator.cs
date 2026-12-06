// <copyright file="AlertFieldsValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Operations;
using FluentValidation;

namespace FatturaFacile.Application.Operations.Alerts;

/// <summary>
/// The rules of "StoreAlertRequest" shared by creation and update. Blank strings count as missing (Laravel
/// "TrimStrings" and "ConvertEmptyStringsToNull").
/// </summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class AlertFieldsValidator<T> : AbstractValidator<T>
    where T : IAlertFields
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AlertFieldsValidator{T}"/> class.
    /// </summary>
    /// <param name="titleRequired"><see langword="true"/> on creation ("required"), <see langword="false"/> on update ("sometimes").</param>
    protected AlertFieldsValidator(bool titleRequired)
    {
        _ = When(r => titleRequired || r.Title.HasValue, () =>
            RuleFor(r => r.Title.Value).NotEmpty().MaximumLength(Alert.TitleMaxLength).OverridePropertyName("title"));

        _ = When(r => r.Message.IsFilled(), () =>
            RuleFor(r => r.Message.Value).MaximumLength(Alert.MessageMaxLength).OverridePropertyName("message"));

        _ = When(r => r.Severity.HasValue, () =>
            RuleFor(r => r.Severity.Value)
                .Must(AlertSeverity.IsValid)
                .WithMessage("The selected severity is invalid.")
                .OverridePropertyName("severity"));

        _ = When(r => r.AlertableId.Value is not null || r.AlertableType.IsFilled(), () =>
        {
            _ = RuleFor(r => r.AlertableType.Value)
                .Must(AlertTargetTypes.IsValid)
                .WithMessage("The selected alertable type is invalid.")
                .OverridePropertyName("alertable_type");
            _ = RuleFor(r => r.AlertableId.Value).NotNull().OverridePropertyName("alertable_id");
        });

        _ = When(r => r.EndsAt.Value is not null, () =>
            RuleFor(r => r.EndsAt.Value)
                .Must((request, endsAt) => request.StartsAt.Value is { } startsAt && endsAt > startsAt)
                .WithMessage("The ends at field must be a date after starts at.")
                .OverridePropertyName("ends_at"));
    }
}
