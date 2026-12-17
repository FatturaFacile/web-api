// <copyright file="UpdateAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Validates <see cref="UpdateAuditCommand"/>.</summary>
public sealed class UpdateAuditCommandValidator : AbstractValidator<UpdateAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="UpdateAuditCommandValidator"/> class.</summary>
    /// <param name="rules">The rules.</param>
    public UpdateAuditCommandValidator(AuditRules rules)
    {
        this.Check((command, failures) => AuditRules.Check(failures, command, creating: false));
        this.CheckLookups((command, failures, cancellationToken) => rules.CheckLeadAuditorAsync(failures, command.LeadAuditorId.Value, cancellationToken));
    }
}
