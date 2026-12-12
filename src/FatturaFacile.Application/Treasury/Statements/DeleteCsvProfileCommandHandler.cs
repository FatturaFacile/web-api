// <copyright file="DeleteCsvProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Handles <see cref="DeleteCsvProfileCommand"/>.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteCsvProfileCommandHandler(IRepository<StatementCsvProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteCsvProfileCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteCsvProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteCsvProfileCommand command, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetByIdAsync(command.ProfileId, cancellationToken).ConfigureAwait(false)
            ?? throw TreasuryErrors.CsvProfileNotFound();
        profiles.Remove(profile);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
