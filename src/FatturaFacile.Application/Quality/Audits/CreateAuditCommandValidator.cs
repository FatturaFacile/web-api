// <copyright file="CreateAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Validates <see cref="CreateAuditCommand"/>.</summary>
public sealed class CreateAuditCommandValidator : AbstractValidator<CreateAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateAuditCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public CreateAuditCommandValidator(AuditRules rules)
    {
        this.Check((command, failures) =>
        {
            AuditRules.Check(failures, command, creating: true);
            AuditRules.CheckChecklist(failures, command.Checklist.Value);
        });
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckLeadAuditorAsync(failures, command.LeadAuditorId.Value, cancellationToken));
    }
}
