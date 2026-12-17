// <copyright file="DossierLookups.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.Dossier;

/// <summary>Reference checks of a dossier write.</summary>
/// <param name="references">The HR references.</param>
/// <param name="companies">The legal entities.</param>
public sealed class DossierLookups(HrReferences references, IRepository<Company> companies)
{
    /// <summary>Checks the department and the legal entity.</summary>
    /// <param name="fields">The fields.</param>
    /// <param name="failures">The failures.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(DossierFields fields, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(fields);
        ArgumentNullException.ThrowIfNull(failures);
        return CheckCoreAsync(fields, failures, cancellationToken);
    }

    private async Task CheckCoreAsync(DossierFields fields, ICollection<ValidationFailure> failures, CancellationToken cancellationToken)
    {
        await references.DepartmentAsync(failures, "department_id", fields.DepartmentId, cancellationToken).ConfigureAwait(false);
        if (fields.LegalEntityId.Or(fallback: null) is { } entity && !await companies.AnyAsync(x => x.Id == entity, cancellationToken).ConfigureAwait(false))
        {
            ContractRules.Add(failures, "legal_entity_id", "The selected legal entity id is invalid.");
        }
    }
}
