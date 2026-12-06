// <copyright file="CreateAccrualCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Ledger.Accruals;

/// <summary>
/// Handles <see cref="CreateAccrualCommand"/>.
/// </summary>
/// <param name="service">The accrual service.</param>
public sealed class CreateAccrualCommandHandler(AccrualService service) : IRequestHandler<CreateAccrualCommand, AccrualDto>
{
    /// <inheritdoc/>
    public Task<AccrualDto> Handle(CreateAccrualCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AccrualDto> HandleCoreAsync(CreateAccrualCommand command, CancellationToken cancellationToken)
    {
        var draft = new AccrualDraft(
            command.AccrualType!,
            command.Description!,
            command.TotalAmount!.Value,
            command.CoverageStart!.Value,
            command.CoverageEnd!.Value,
            command.CutoffDate!.Value,
            command.IncomeStatementAccountId!.Value,
            command.BalanceSheetAccountId!.Value,
            command.CostCenterId);
        var created = await service.CreateAsync(draft, cancellationToken).ConfigureAwait(false);
        return AccrualDto.From(created.Accrual, created.Entry);
    }
}
