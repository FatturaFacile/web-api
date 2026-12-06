// <copyright file="RfqWorkspace.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Buying.Requisitions;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// What every RFQ command needs around its own rules: loading the RFQ, keeping the audit trail, saving and presenting the
/// result, and the clock and caller.
/// </summary>
/// <param name="loader">The RFQ loader.</param>
/// <param name="rfqs">The RFQ repository.</param>
/// <param name="journal">The RFQ journal.</param>
/// <param name="context">The caller and the clock.</param>
/// <param name="assembler">The RFQ assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RfqWorkspace(
    RfqLoader loader,
    IRepository<Rfq> rfqs,
    RfqJournal journal,
    RfqCallContext context,
    RfqAssembler assembler,
    IUnitOfWork unitOfWork)
{
    /// <summary>
    /// Gets the current instant (UTC).
    /// </summary>
    public DateTime UtcNow => context.UtcNow;

    /// <summary>
    /// Gets the current day (UTC).
    /// </summary>
    public DateOnly Today => context.Today;

    /// <summary>
    /// Gets the signed-in user, if any.
    /// </summary>
    public Guid? UserId => context.UserId;

    /// <summary>
    /// Loads an RFQ of the current tenant.
    /// </summary>
    /// <param name="id">The identifier of the RFQ.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The RFQ.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The RFQ does not exist (404).</exception>
    public Task<Rfq> RequireAsync(Guid id, CancellationToken cancellationToken) => loader.RequireAsync(id, cancellationToken);

    /// <summary>
    /// Marks an RFQ changed.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    public void Update(Rfq rfq) => rfqs.Update(rfq);

    /// <summary>
    /// Takes the next RFQ number of the current year.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextNumberAsync(CancellationToken cancellationToken) => journal.NextNumberAsync(context.UtcNow.Year, cancellationToken);

    /// <summary>
    /// Records the creation of an RFQ.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="suppliers">The number of invited suppliers.</param>
    /// <param name="lines">The number of lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordCreatedAsync(Rfq rfq, int suppliers, int lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        return journal.RecordCreatedAsync(rfq.Id, rfq.RfqNumber, suppliers, lines, cancellationToken);
    }

    /// <summary>
    /// Records an event of an RFQ.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="name">The event name.</param>
    /// <param name="payload">The event payload.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the event is recorded.</returns>
    public Task RecordAsync(Rfq rfq, string name, IReadOnlyDictionary<string, object?> payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        return journal.RecordAsync(rfq.Id, name, payload, cancellationToken);
    }

    /// <summary>
    /// Saves every change of the operation.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are saved.</returns>
    public async Task SaveAsync(CancellationToken cancellationToken) =>
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    /// <summary>
    /// Presents an RFQ.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="include">The parts to include.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<RfqDto> PresentAsync(Rfq rfq, RfqInclude include, CancellationToken cancellationToken) =>
        assembler.AssembleAsync(rfq, include, cancellationToken);
}
