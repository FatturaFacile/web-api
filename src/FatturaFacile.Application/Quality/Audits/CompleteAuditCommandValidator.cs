// <copyright file="CompleteAuditCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.Quality.Audits;

/// <summary>Validates <see cref="CompleteAuditCommand"/>.</summary>
public sealed class CompleteAuditCommandValidator : AbstractValidator<CompleteAuditCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CompleteAuditCommandValidator"/> class.</summary>
    public CompleteAuditCommandValidator()
    {
        this.Check((command, failures) => ContractRules.Text(failures, "summary", command.Summary, Presence.Optional, 4000));
    }
}
