// <copyright file="UpdateClmClauseTemplateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Clm;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Clm.ClauseTemplates;

/// <summary>
/// Validates <see cref="UpdateClmClauseTemplateCommand"/>.
/// </summary>
public sealed class UpdateClmClauseTemplateCommandValidator : ClmClauseTemplateFieldsValidator<UpdateClmClauseTemplateCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UpdateClmClauseTemplateCommandValidator"/> class.
    /// </summary>
    /// <param name="templates">The clause templates.</param>
    public UpdateClmClauseTemplateCommandValidator(IRepository<ClmClauseTemplate> templates)
        : base(isCreate: false)
    {
        ArgumentNullException.ThrowIfNull(templates);
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            // The library templates of the platform may share a code with those of the company
            if (command.Code.Value is { } code
                && await templates.AnyAsync(t => t.TenantId != null && t.Code == code && t.Id != command.Id, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "code", "The code has already been taken.");
            }
        });
    }
}
