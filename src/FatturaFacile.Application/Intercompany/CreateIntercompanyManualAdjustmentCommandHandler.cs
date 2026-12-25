// <copyright file="CreateIntercompanyManualAdjustmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Domain.Intercompany;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Handles <see cref="CreateIntercompanyManualAdjustmentCommand"/>.
/// </summary>
/// <param name="access">The run access.</param>
/// <param name="workflows">The run workflow.</param>
/// <param name="scope">The group access.</param>
/// <param name="adjustments">The manual adjustments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateIntercompanyManualAdjustmentCommandHandler(
    IntercompanyRunAccess access,
    IntercompanyRunWorkflows workflows,
    IntercompanyGroupScope scope,
    IRepository<IntercompanyManualAdjustment> adjustments,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateIntercompanyManualAdjustmentCommand, IntercompanyManualAdjustmentDto>
{
    /// <inheritdoc />
    public Task<IntercompanyManualAdjustmentDto> Handle(CreateIntercompanyManualAdjustmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static IntercompanyManualLine Normalize(IntercompanyManualLineInput input, IReadOnlyList<Guid> entities)
    {
        if (input.EntityTenantId is { } entity && !entities.Contains(entity))
        {
            throw IntercompanyErrors.EntityNotInGroup();
        }

        var debit = Math.Round(input.Debit ?? 0m, 4, MidpointRounding.AwayFromZero);
        var credit = Math.Round(input.Credit ?? 0m, 4, MidpointRounding.AwayFromZero);
        if ((debit > 0m) == (credit > 0m))
        {
            throw IntercompanyErrors.AdjustmentLineInvalid();
        }

        var code = input.AccountCode!.Trim();
        var name = string.IsNullOrWhiteSpace(input.AccountName) ? code : input.AccountName.Trim();
        return new IntercompanyManualLine(input.EntityTenantId, code, name, input.AccountType!, debit, credit);
    }

    private async Task<IntercompanyManualAdjustmentDto> HandleCoreAsync(CreateIntercompanyManualAdjustmentCommand request, CancellationToken cancellationToken)
    {
        var (run, group) = await access.GetAsync(request.RunId, cancellationToken).ConfigureAwait(false);
        await workflows.EnsureEditableAsync(run, cancellationToken).ConfigureAwait(false);
        var entities = await scope.EntityIdsAsync(group, cancellationToken).ConfigureAwait(false);
        var lines = request.Lines!.Select(l => Normalize(l, entities)).ToList();
        var debit = lines.Sum(l => l.Debit);
        if (debit != lines.Sum(l => l.Credit))
        {
            throw IntercompanyErrors.AdjustmentUnbalanced();
        }

        var adjustment = new IntercompanyManualAdjustment
        {
            RunId = run.Id,
            Reference = request.Reference!.Trim(),
            Reason = request.Reason!.Trim(),
            Amount = debit,
            Lines = JsonSerializer.Serialize(lines),
        };
        adjustment.AssignTenant(run.TenantId);
        await adjustments.AddAsync(adjustment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<IntercompanyManualAdjustmentDto>(adjustment);
    }
}
