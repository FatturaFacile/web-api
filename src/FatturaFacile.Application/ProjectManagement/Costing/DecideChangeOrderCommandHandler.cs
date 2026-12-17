// <copyright file="DecideChangeOrderCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Application.ProjectManagement.Tasks;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Costing;

/// <summary>Handles <see cref="DecideChangeOrderCommand"/>.</summary>
/// <param name="access">The access.</param>
/// <param name="projects">The projects.</param>
/// <param name="journal">The journal.</param>
/// <param name="application">The application.</param>
/// <param name="orders">The orders.</param>
/// <param name="lines">The lines.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
/// <param name="currentUser">The currentUser.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DecideChangeOrderCommandHandler(
    PrjAccess access,
    ProjectBook projects,
    PrjJournal journal,
    ChangeOrderApplication application,
    IRepository<PrjChangeOrder> orders,
    IRepository<PrjChangeOrderLine> lines,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    TimeProvider clock,
    IMapper mapper) : IRequestHandler<DecideChangeOrderCommand, ChangeOrderDto>
{
    /// <inheritdoc/>
    public Task<ChangeOrderDto> Handle(DecideChangeOrderCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChangeOrderDto> HandleCoreAsync(DecideChangeOrderCommand request, CancellationToken cancellationToken)
    {

        var order = await orders.GetByIdAsync(request.ChangeOrderId, cancellationToken).ConfigureAwait(false) ?? throw CostingErrors.ChangeOrderNotFound();
        var project = await projects.RequireAsync(order.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        if (!string.Equals(order.Status, PrjCostVocabulary.Submitted, StringComparison.Ordinal))
        {
            throw CostingErrors.ChangeAlreadyDecided(order.Status);
        }

        var found = await lines.ListAsync(l => l.ChangeOrderId == order.Id, cancellationToken).ConfigureAwait(false);
        var now = clock.GetUtcNow().UtcDateTime;
        if (request.Approve)
        {
            TaskBook.EnsureOpen(project);
            order.Status = PrjCostVocabulary.CustomerApproved;
            order.ApprovedBy = currentUser.UserId;
            order.ApprovedAt = now;
            order.AppliedAt = now;
            await application.ApplyAsync(project, order, found, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            order.Status = PrjCostVocabulary.Rejected;
            order.RejectedAt = now;
            order.RejectionReason = request.Reason.Value;
            await journal.RecordAsync(project, "change_order_rejected", $"Change order {order.OrderNumber} rejected: {order.RejectionReason}", before: null, after: null, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChangeOrderDto>(order) with { Lines = mapper.Map<List<ChangeOrderLineDto>>(found) };
    }
}
