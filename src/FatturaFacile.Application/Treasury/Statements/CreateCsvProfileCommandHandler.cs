// <copyright file="CreateCsvProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;
using MediatR;

namespace FatturaFacile.Application.Treasury.Statements;

/// <summary>
/// Handles <see cref="CreateCsvProfileCommand"/>: the name must not be in use in the tenant.
/// </summary>
/// <param name="profiles">The profiles.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCsvProfileCommandHandler(IRepository<StatementCsvProfile> profiles, IUnitOfWork unitOfWork)
    : IRequestHandler<CreateCsvProfileCommand, CsvProfileDto>
{
    /// <inheritdoc/>
    public Task<CsvProfileDto> Handle(CreateCsvProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CsvProfileDto> HandleCoreAsync(CreateCsvProfileCommand command, CancellationToken cancellationToken)
    {
        var name = command.Name.Value!;
        if (await profiles.AnyAsync(p => p.Name == name, cancellationToken).ConfigureAwait(false))
        {
            throw TreasuryErrors.CsvProfileNameTaken();
        }

        var profile = new StatementCsvProfile(
            name,
            command.Currency.Value!,
            command.Delimiter.Value!,
            command.HasHeader.Value!.Value,
            command.DateFormat.Value!,
            command.DecimalSeparator.Value!,
            string.IsNullOrEmpty(command.ThousandsSeparator.Value) ? null : command.ThousandsSeparator.Value,
            string.IsNullOrWhiteSpace(command.AccountIban.Value) ? null : command.AccountIban.Value,
            JsonSerializer.Serialize(command.Columns.Value));
        await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CsvProfilePresenter.Present(profile);
    }
}
