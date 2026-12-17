// <copyright file="ProcedureRules.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>The input rules of procedures.</summary>
public static class ProcedureRules
{
    /// <summary>Checks the fields of a procedure.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The fields.</param>
    /// <param name="creating">Whether the procedure is being created.</param>
    public static void Check(ICollection<ValidationFailure> failures, ProcedureFields body, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        ContractRules.Text(failures, "title", body.Title, creating ? Presence.Required : Presence.RequiredWhenSent, 190);
        ContractRules.Text(failures, "description", body.Description, Presence.Optional, 4000);
        if (body.DocumentId.Value is not null)
        {
            ContractRules.Add(failures, "document_id", "The selected document id is invalid.");
        }
    }

    /// <summary>Checks that the owner, when sent, belongs to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="references">The references of the quality records.</param>
    /// <param name="body">The fields.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public static Task CheckOwnerAsync(ICollection<ValidationFailure> failures, NonconformityReferences references, ProcedureFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(references);
        ArgumentNullException.ThrowIfNull(body);
        return references.CheckOwnerAsync(failures, body.OwnerId.Value, cancellationToken);
    }
}
