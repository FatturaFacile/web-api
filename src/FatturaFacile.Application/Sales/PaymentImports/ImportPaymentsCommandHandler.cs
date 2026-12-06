// <copyright file="ImportPaymentsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// Handles <see cref="ImportPaymentsCommand"/> (Laravel "ImportBankPayments::execute"): the credits of the statement are
/// stored, the ones already imported are skipped as duplicates, the others are matched to an open invoice and booked as
/// payments; a credit that cannot be booked stays unmatched with a note. A file that is not a camt statement is refused with
/// a 422 problem.
/// </summary>
/// <param name="imports">The import repository.</param>
/// <param name="lines">The credit repository.</param>
/// <param name="matcher">The invoice matcher.</param>
/// <param name="booker">The service that books a credit as a payment.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="assembler">The DTO assembler.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ImportPaymentsCommandHandler(
    IRepository<PaymentImport> imports,
    IRepository<PaymentImportLine> lines,
    PaymentImportMatcher matcher,
    PaymentImportBooker booker,
    ICurrentUserService currentUser,
    PaymentImportAssembler assembler,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ImportPaymentsCommand, PaymentImportDto>
{
    /// <inheritdoc/>
    public Task<PaymentImportDto> Handle(ImportPaymentsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PaymentImportDto> HandleCoreAsync(ImportPaymentsCommand command, CancellationToken cancellationToken)
    {
        var credits = CamtCreditParser.Parse(command.Content!);
        var paymentImport = new PaymentImport(Path.GetFileName(command.FileName.AsSpan()).ToString(), currentUser.UserId);
        paymentImport.SetTotalEntries(credits.Count);
        await imports.AddAsync(paymentImport, cancellationToken).ConfigureAwait(false);

        var matched = 0;
        var duplicates = 0;
        var fees = 0m;
        foreach (var credit in credits)
        {
            if (await lines.AnyAsync(l => l.EntryHash == credit.Hash, cancellationToken).ConfigureAwait(false))
            {
                duplicates++;
                continue;
            }

            var line = new PaymentImportLine(paymentImport.Id, credit.Hash, credit.Amount, credit.Currency);
            line.SetDetails(credit.BookingDate, credit.Reference, credit.RemittanceInfo, credit.DebtorName, credit.FeeAmount, credit.ReferenceType);
            await lines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            fees += credit.FeeAmount;
            if (await matcher.FindAsync(credit, cancellationToken).ConfigureAwait(false) is { } invoice
                && await booker.BookAsync(invoice, line, credit.EntryReference, cancellationToken).ConfigureAwait(false))
            {
                matched++;
            }

            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        paymentImport.SetOutcome(matched, duplicates, Math.Round(fees, 2, MidpointRounding.AwayFromZero));
        imports.Update(paymentImport);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await assembler.AssembleAsync(paymentImport, cancellationToken).ConfigureAwait(false);
    }
}
