// <copyright file="PublishShiftsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.Shifts;

/// <summary>Validates <see cref="PublishShiftsCommand"/>.</summary>
public sealed class PublishShiftsCommandValidator : AbstractValidator<PublishShiftsCommand>
{
    /// <summary>The shortest acknowledgement reason.</summary>
    public const int MinimumReason = 3;

    /// <summary>The longest acknowledgement reason.</summary>
    public const int MaximumReason = 1000;

    /// <summary>Initializes a new instance of the <see cref="PublishShiftsCommandValidator"/> class.</summary>
    /// <param name="hr">The human resources reference rules.</param>
    public PublishShiftsCommandValidator(HrReferences hr)
    {
        ArgumentNullException.ThrowIfNull(hr);
        this.Check<PublishShiftsCommand>((command, failures) =>
        {
            ShiftPeriodRules.Check(failures, command.From, command.To);
            ContractRules.Text(failures, "acknowledgement_reason", command.AcknowledgementReason, Presence.Optional, MaximumReason);
            if (command.AcknowledgementReason.Value is { } reason && reason.Length < MinimumReason)
            {
                ContractRules.Add(failures, "acknowledgement_reason", string.Create(CultureInfo.InvariantCulture, $"The acknowledgement reason field must be at least {MinimumReason} characters."));
            }
        });
        this.CheckLookups<PublishShiftsCommand>((command, failures, cancellationToken) => hr.DepartmentAsync(failures, "department_id", command.DepartmentId, cancellationToken));
    }
}
