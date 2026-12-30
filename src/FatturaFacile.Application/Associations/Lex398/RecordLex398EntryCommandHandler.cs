// <copyright file="RecordLex398EntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Lex398;

/// <summary>Handles <see cref="RecordLex398EntryCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="register">The register.</param>
/// <param name="entries">The entries.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordLex398EntryCommandHandler(
    AssociationCapabilityGate gate,
    Lex398Register register,
    IRepository<AssociationLex398Entry> entries,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
    : IRequestHandler<RecordLex398EntryCommand, Lex398EntryDto>
{
    /// <inheritdoc/>
    public Task<Lex398EntryDto> Handle(RecordLex398EntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Lex398EntryDto> HandleCoreAsync(RecordLex398EntryCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireFinanceAsync(cancellationToken).ConfigureAwait(false);
        await register.EnsureEnabledAsync(cancellationToken).ConfigureAwait(false);
        var taxable = request.TaxableAmount!.Value;
        var vat = request.VatAmount ?? 0m;
        var entry = new AssociationLex398Entry
        {
            EntryDate = request.EntryDate!.Value,
            DocumentNumber = request.DocumentNumber!,
            Counterparty = request.Counterparty,
            Description = request.Description,
            TaxableAmount = taxable,
            VatRate = request.VatRate,
            VatAmount = vat,
            TotalAmount = taxable + vat,
            SourceType = AssociationLex398Entry.ManualSource,
            RecordedBy = currentUser.UserId,
        };
        await entries.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Lex398Register.ToDto(entry);
    }
}
