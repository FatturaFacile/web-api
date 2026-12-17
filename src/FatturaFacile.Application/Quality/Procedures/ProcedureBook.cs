// <copyright file="ProcedureBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Procedures;

/// <summary>Loads, describes and audits procedures.</summary>
/// <param name="procedures">The procedures.</param>
/// <param name="journal">The audit journal.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ProcedureBook(IRepository<QualityProcedure> procedures, NonconformityJournal journal, IMapper mapper)
{
    /// <summary>Loads a procedure.</summary>
    /// <param name="id">The procedure.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored record.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The procedure does not exist.</exception>
    public async Task<QualityProcedure> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await procedures.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.ProcedureNotFound();

    /// <summary>Describes a procedure.</summary>
    /// <param name="procedure">The procedure.</param>
    /// <returns>The description.</returns>
    public ProcedureDto Describe(QualityProcedure procedure) => mapper.Map<ProcedureDto>(procedure);

    /// <summary>Writes a domain event of a procedure on the audit ledger.</summary>
    /// <param name="procedure">The procedure.</param>
    /// <param name="action">The action.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AuditAsync(QualityProcedure procedure, string action, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(procedure);
        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["code"] = procedure.Code, ["version"] = procedure.Version };
        return journal.AuditAsync(action, nameof(QualityProcedure), procedure.Id, details, cancellationToken);
    }
}
