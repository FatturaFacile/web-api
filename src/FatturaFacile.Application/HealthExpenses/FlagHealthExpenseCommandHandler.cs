// <copyright file="FlagHealthExpenseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.HealthExpenses;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>Handles <see cref="FlagHealthExpenseCommand"/>.</summary>
/// <param name="settings">The settings reader.</param>
/// <param name="documents">The document reader.</param>
/// <param name="expenses">The expenses.</param>
/// <param name="protector">Protects the fiscal code of the patient.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class FlagHealthExpenseCommandHandler(
    HealthExpenseSettingsReader settings,
    HealthExpenseDocumentReader documents,
    IRepository<HealthExpense> expenses,
    ISecretProtector protector,
    IMapper mapper,
    IUnitOfWork unitOfWork)
    : IRequestHandler<FlagHealthExpenseCommand, HealthExpenseDto>
{
    /// <inheritdoc/>
    public Task<HealthExpenseDto> Handle(FlagHealthExpenseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<HealthExpenseDto> HandleCoreAsync(FlagHealthExpenseCommand request, CancellationToken cancellationToken)
    {
        if (await settings.FindAsync(cancellationToken).ConfigureAwait(false) is not { IsEnabled: true })
        {
            throw HealthExpenseErrors.Disabled();
        }

        var documentType = request.DocumentType!;
        var documentId = request.DocumentId!.Value;
        var document = await documents.RequireAsync(documentType, documentId, cancellationToken).ConfigureAwait(false);
        if (await expenses.AnyAsync(e => e.DocumentType == documentType && e.DocumentId == documentId, cancellationToken).ConfigureAwait(false))
        {
            throw HealthExpenseErrors.AlreadyFlagged();
        }

        var paymentDate = request.PaymentDate!.Value;
        var advance = request.IsAdvancePayment ?? false;
        if (document.IssueDate > paymentDate && !advance)
        {
            throw HealthExpenseErrors.PaymentBeforeIssue();
        }

        var opposition = request.PatientOpposition ?? false;
        var expense = new HealthExpense
        {
            DocumentType = documentType,
            DocumentId = documentId,
            DocumentKind = string.Equals(documentType, HealthExpenseDocumentTypes.Invoice, StringComparison.Ordinal) ? "F" : "D",
            DocumentNumber = document.Number,
            IssueDate = document.IssueDate,
            PaymentDate = paymentDate,
            IsAdvancePayment = advance,
            ExpenseType = request.ExpenseType!,
            ExpenseFlag = request.ExpenseFlag,
            Amount = Math.Round(request.Amount ?? document.GrossTotal, 2, MidpointRounding.AwayFromZero),
            TaxRate = request.TaxRate is { } rate ? Math.Round(rate, 2, MidpointRounding.AwayFromZero) : null,
            VatNature = request.VatNature,
            DeviceNumber = request.DeviceNumber ?? "1",
            PatientFiscalCodeProtected = opposition || request.PatientFiscalCode is null ? null : protector.Protect(request.PatientFiscalCode),
            PatientOpposition = opposition,
            PaymentTraceable = request.PaymentTraceable!.Value,
        };
        await expenses.AddAsync(expense, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<HealthExpenseDto>(expense);
    }
}
