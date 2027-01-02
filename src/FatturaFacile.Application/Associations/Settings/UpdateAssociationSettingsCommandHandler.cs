// <copyright file="UpdateAssociationSettingsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Settings;

/// <summary>Saves the settings, creating them the first time.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="settings">The settings.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateAssociationSettingsCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationSetting> settings,
    IRepository<LedgerAccount> accounts,
    IUnitOfWork unitOfWork)
    : IRequestHandler<UpdateAssociationSettingsCommand, AssociationSettingsDto>
{
    /// <inheritdoc/>
    public Task<AssociationSettingsDto> Handle(UpdateAssociationSettingsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AssociationSettingsDto> HandleCoreAsync(UpdateAssociationSettingsCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var rows = await settings.ListAsync(_ => true, cancellationToken).ConfigureAwait(false);
        var row = rows.Count > 0 ? rows[0] : new AssociationSetting();
        foreach (var name in AssociationSettingFields.Names)
        {
            if (request.Values.TryGetValue(name, out var value))
            {
                await CheckAccountAsync(name, value, cancellationToken).ConfigureAwait(false);
                _ = AssociationSettingFields.TryApply(row, name, value);
            }
        }

        if (rows.Count > 0)
        {
            settings.Update(row);
        }
        else
        {
            await settings.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return AssociationSettingsMapping.ToDto(row);
    }

    private async Task CheckAccountAsync(string name, JsonElement value, CancellationToken cancellationToken)
    {
        if (AssociationSettingFields.Accounts.Contains(name, StringComparer.Ordinal)
            && value.ValueKind == JsonValueKind.String
            && Guid.TryParse(value.GetString(), out var id)
            && !await accounts.AnyAsync(a => a.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField(name, $"The selected {name} does not exist.");
        }
    }
}
