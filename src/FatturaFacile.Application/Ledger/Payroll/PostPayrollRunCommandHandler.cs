// <copyright file="PostPayrollRunCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Payroll;

/// <summary>
/// Handles <see cref="PostPayrollRunCommand"/>: the accounting access is checked first (Laravel policy "manageSettings"). The posting runs
/// in its own transaction; a refusal is kept on the posting, saved, and thrown so the caller reads the reason.
/// </summary>
/// <param name="access">The accounting access check.</param>
/// <param name="postings">The posting repository.</param>
/// <param name="service">The payroll ledger service.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PostPayrollRunCommandHandler(
    LedgerAccountingAccess access,
    IRepository<PayrollLedgerPosting> postings,
    PayrollLedgerService service,
    IUnitOfWork unitOfWork) : IRequestHandler<PostPayrollRunCommand, PayrollLedgerPostingDto>
{
    /// <inheritdoc/>
    public Task<PayrollLedgerPostingDto> Handle(PostPayrollRunCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayrollLedgerPostingDto> HandleCoreAsync(PostPayrollRunCommand request, CancellationToken cancellationToken)
    {
        await access.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var posting = (await postings.ListAsync(p => p.PayrollRunId == request.RunId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
            ?? throw PayrollPostingErrors.Missing();
        await using var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        try
        {
            var done = await service.RetryAsync(posting, cancellationToken).ConfigureAwait(false);
            postings.Update(done);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return PayrollLedgerPostingDto.From(done);
        }
        catch (RequestValidationException refusal)
        {
            await transaction.RollbackAsync(cancellationToken).ConfigureAwait(false);
            await RememberAsync(posting, refusal, cancellationToken).ConfigureAwait(false);
            throw;
        }
    }

    private async Task RememberAsync(PayrollLedgerPosting posting, RequestValidationException refusal, CancellationToken cancellationToken)
    {
        posting.Remember(PayrollPostingErrors.ReasonOf(refusal));
        postings.Update(posting);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
