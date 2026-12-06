// <copyright file="SavePaymentTermCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// Handles <see cref="SavePaymentTermCommand"/>: the supplied installments replace the stored ones.
/// </summary>
/// <param name="terms">The payment term repository.</param>
/// <param name="installments">The installment repository.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SavePaymentTermCommandHandler(
    IRepository<PaymentTerm> terms,
    IRepository<PaymentTermInstallment> installments,
    ITenantProvider tenants,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<SavePaymentTermCommand, PaymentTermDto>
{
    /// <inheritdoc/>
    public Task<PaymentTermDto> Handle(SavePaymentTermCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(PaymentTerm term, SavePaymentTermCommand command)
    {
        if (command.Code.HasValue)
        {
            term.Recode(command.Code.Value!);
        }

        if (command.Name.HasValue)
        {
            term.Rename(command.Name.Value!);
        }

        if (command.Days.HasValue)
        {
            term.ChangeDays(command.Days.Value);
        }

        if (command.EndOfMonth.HasValue)
        {
            term.SetEndOfMonth(command.EndOfMonth.Value ?? false);
        }

        if (command.DiscountPercent.HasValue || command.DiscountDays.HasValue)
        {
            var percent = command.DiscountPercent.Or(term.DiscountPercent);
            var days = command.DiscountDays.Or(term.DiscountDays);
            var complete = percent is not null && days is not null;
            term.SetDiscount(complete ? percent : null, complete ? days : null);
        }

        if (command.SdiTermsCode.HasValue)
        {
            term.SetSdiTermsCode(command.SdiTermsCode.Value);
        }
    }

    private async Task<PaymentTermDto> HandleCoreAsync(SavePaymentTermCommand command, CancellationToken cancellationToken)
    {
        PaymentTerm term;
        IReadOnlyList<PaymentTermInstallment> current;
        if (command.Id is { } id)
        {
            term = await terms.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
                ?? throw EntityNotFoundException.For(nameof(PaymentTerm), id);
            current = await installments.ListAsync(i => i.PaymentTermId == id, cancellationToken).ConfigureAwait(false);
            Apply(term, command);
        }
        else
        {
            term = new PaymentTerm(command.Code.Value!, command.Name.Value!);
            current = [];
            Apply(term, command);
            await terms.AddAsync(term, cancellationToken).ConfigureAwait(false);
        }

        if (command.Installments.HasValue)
        {
            foreach (var stale in current)
            {
                installments.Remove(stale);
            }

            current = await AddInstallmentsAsync(term, command.Installments.Value ?? [], cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return PaymentTermProjection.Assemble(mapper, term, current);
    }

    private async Task<IReadOnlyList<PaymentTermInstallment>> AddInstallmentsAsync(PaymentTerm term, IReadOnlyList<PaymentTermInstallmentInput> inputs, CancellationToken cancellationToken)
    {
        var tenant = term.TenantId ?? tenants.TenantId;
        var created = new List<PaymentTermInstallment>(inputs.Count);
        foreach (var (input, index) in inputs.Select((input, index) => (input, index)))
        {
            var installment = new PaymentTermInstallment(term.Id, tenant, index + 1, input.Percent!.Value, input.Days!.Value);
            await installments.AddAsync(installment, cancellationToken).ConfigureAwait(false);
            created.Add(installment);
        }

        return created;
    }
}
