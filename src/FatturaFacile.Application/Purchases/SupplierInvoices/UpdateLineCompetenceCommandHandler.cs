// <copyright file="UpdateLineCompetenceCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.SupplierInvoices;

/// <summary>
/// Handles <see cref="UpdateLineCompetenceCommand"/> (Laravel "SupplierCostRuleController::updateLineCompetence").
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="lines">The line repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class UpdateLineCompetenceCommandHandler(IRepository<PassiveInvoice> invoices, IRepository<PassiveInvoiceLine> lines, IUnitOfWork unitOfWork, IMapper mapper)
    : IRequestHandler<UpdateLineCompetenceCommand, PassiveInvoiceLineDto>
{
    /// <inheritdoc/>
    public Task<PassiveInvoiceLineDto> Handle(UpdateLineCompetenceCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PassiveInvoiceLineDto> HandleCoreAsync(UpdateLineCompetenceCommand command, CancellationToken cancellationToken)
    {
        if (!await invoices.AnyAsync(i => i.Id == command.InvoiceId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(PassiveInvoice), command.InvoiceId);
        }

        var line = await lines.GetByIdAsync(command.LineId, cancellationToken).ConfigureAwait(false);
        if (line is null || line.PassiveInvoiceId != command.InvoiceId)
        {
            throw EntityNotFoundException.For(nameof(PassiveInvoiceLine), command.LineId);
        }

        line.SetCompetence(command.StartDate, command.EndDate);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<PassiveInvoiceLineDto>(line);
    }
}
