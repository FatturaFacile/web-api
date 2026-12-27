// <copyright file="UpdateIntegrationCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.CollaborationWorkspace;
using FluentValidation;

namespace FatturaFacile.Application.CollaborationWorkspace;

/// <summary>Validates <see cref="UpdateIntegrationCommand"/>.</summary>
public sealed class UpdateIntegrationCommandValidator : AbstractValidator<UpdateIntegrationCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateIntegrationCommandValidator"/> class.</summary>
    public UpdateIntegrationCommandValidator()
    {
        _ = RuleFor(c => c.Input.DefaultAlertsChannelId).MaximumLength(WorkspaceIntegration.ExternalIdMaxLength).OverridePropertyName("default_alerts_channel_id");
    }
}
