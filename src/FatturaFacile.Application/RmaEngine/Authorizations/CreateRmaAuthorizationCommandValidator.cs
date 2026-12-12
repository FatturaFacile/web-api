// <copyright file="CreateRmaAuthorizationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.RmaEngine;
using FluentValidation;
using FluentValidation.Results;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Validates <see cref="CreateRmaAuthorizationCommand"/> (Laravel "CreateRmaRequest").
/// </summary>
public sealed class CreateRmaAuthorizationCommandValidator : AbstractValidator<CreateRmaAuthorizationCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateRmaAuthorizationCommandValidator"/> class.
    /// </summary>
    public CreateRmaAuthorizationCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            var failures = new List<ValidationFailure>();
            Check(failures, command);
            foreach (var failure in failures)
            {
                context.AddFailure(failure);
            }
        });
    }

    private static void Check(List<ValidationFailure> failures, CreateRmaAuthorizationCommand command)
    {
        _ = ContractRules.Filled(failures, "customer_id", command.CustomerId, Presence.Required);
        ContractRules.OneOf(failures, "return_channel", command.ReturnChannel, Presence.Required, RmaEngineChannels.All);
        ContractRules.OneOf(failures, "source_type", command.SourceType, Presence.Required, RmaEngineSourceTypes.All);
        _ = ContractRules.Filled(failures, "source_id", command.SourceId, Presence.Required);
        _ = ContractRules.Filled(failures, "legal_entity_id", command.LegalEntityId, Presence.Optional);
        ContractRules.Text(failures, "notes", command.Notes, Presence.Optional, RmaAuthorization.NotesMaxLength);
        _ = ContractRules.Filled(failures, "override_window", command.OverrideWindow, Presence.Optional);
        RmaAuthorizationLineRules.Lines(failures, command.Lines);
    }
}
