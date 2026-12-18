// <copyright file="SetWbsLineEtcCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ProjectManagement.Common;
using FatturaFacile.Application.ProjectManagement.Evm;
using FatturaFacile.Application.ProjectManagement.Projects;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.ControlTower;

/// <summary>Handles <see cref="SetWbsLineEtcCommand"/>: the line must belong to a baseline budget of the project.</summary>
/// <param name="book">The projects.</param>
/// <param name="access">The management rights.</param>
/// <param name="lines">The baseline cost lines.</param>
/// <param name="budgets">The baseline budgets.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SetWbsLineEtcCommandHandler(
    ProjectBook book,
    PrjAccess access,
    IRepository<PrjBaselineWbsCostLine> lines,
    IRepository<PrjBaselineBudget> budgets,
    IUnitOfWork unitOfWork) : IRequestHandler<SetWbsLineEtcCommand, BaselineLineDto>
{
    /// <inheritdoc/>
    public Task<BaselineLineDto> Handle(SetWbsLineEtcCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<BaselineLineDto> HandleCoreAsync(SetWbsLineEtcCommand request, CancellationToken cancellationToken)
    {
        var project = await book.RequireAsync(request.ProjectId, cancellationToken).ConfigureAwait(false);
        await access.EnsureCanManageAsync(project, cancellationToken).ConfigureAwait(false);
        var line = (await lines.ListAsync(l => l.Id == request.LineId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw EvmErrors.WbsLineNotFound();
        if (!await budgets.AnyAsync(b => b.Id == line.BaselineBudgetId && b.ProjectId == project.Id, cancellationToken).ConfigureAwait(false))
        {
            throw EvmErrors.WbsLineNotFound();
        }

        line.ManualEtcOverride = request.ManualEtcOverride.Value is { } estimate ? FinancialEvm.Round(estimate) : null;
        lines.Update(line);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return BaselineLineDto.From(line);
    }
}
