// <copyright file="CreateClmClauseTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Validates <see cref="CreateClmClauseTemplateCommand"/>.
/// </summary>
public sealed class CreateClmClauseTemplateCommandValidator : ClmClauseTemplateFieldsValidator<CreateClmClauseTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="CreateClmClauseTemplateCommandValidator"/> class.
    /// </summary>
    /// <param name="templates">The clause templates.</param>
    public CreateClmClauseTemplateCommandValidator(IRepository<ClmClauseTemplate> templates)
        : base(isCreate: true)
    {
        ArgumentNullException.ThrowIfNull(templates);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            // The library templates of the platform may share a code with those of the company
            if (command.Code.Value is { } code
                && await templates.AnyAsync(t => t.TenantId != null && t.Code == code, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }
        });
    }
}
