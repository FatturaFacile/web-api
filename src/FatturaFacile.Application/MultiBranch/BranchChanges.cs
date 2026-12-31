// <copyright file="BranchChanges.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Copies the sent fields of a <see cref="SaveBranchCommand"/> to a branch, normalized.</summary>
public static class BranchChanges
{
    /// <summary>Applies the sent fields.</summary>
    /// <param name="command">The command.</param>
    /// <param name="branch">The branch.</param>
    public static void Apply(SaveBranchCommand command, Branch branch)
    {
        ArgumentNullException.ThrowIfNull(command);
        ArgumentNullException.ThrowIfNull(branch);
        if (command.BranchCode.Value is { } code)
        {
            branch.BranchCode = code.Trim().ToUpperInvariant();
        }

        if (command.Name.Value is { } name)
        {
            branch.Rename(name);
        }

        if (command.BranchType.Value is { } type)
        {
            branch.BranchType = BranchTypeCodes.FromCode(type);
        }

        branch.BurReeEstablishmentId = Text(command.BurReeEstablishmentId, branch.BurReeEstablishmentId);
        branch.ZefixBranchUid = Text(command.ZefixBranchUid, branch.ZefixBranchUid);
        branch.CantonCode = Text(command.CantonCode, branch.CantonCode)?.ToUpperInvariant();
        branch.DefaultLanguage = command.DefaultLanguage.Value ?? branch.DefaultLanguage;
        branch.QrIban = command.QrIban.HasValue ? Compact(command.QrIban.Value) : branch.QrIban;
        branch.BankAccountId = command.BankAccountId.Or(branch.BankAccountId);
        branch.ReaOfficeProvince = Text(command.ReaOfficeProvince, branch.ReaOfficeProvince)?.ToUpperInvariant();
        branch.ReaLocalUnitNumber = Text(command.ReaLocalUnitNumber, branch.ReaLocalUnitNumber);
        branch.SeparateVatActivityArt36Id = command.SeparateVatActivityArt36Id.Or(branch.SeparateVatActivityArt36Id);
        branch.DefaultWarehouseId = command.DefaultWarehouseId.Or(branch.DefaultWarehouseId);
        branch.DefaultBankAccountId = command.DefaultBankAccountId.Or(branch.DefaultBankAccountId);
        branch.DefaultGeoPriceListId = command.DefaultGeoPriceListId.Or(branch.DefaultGeoPriceListId);
        branch.AddressStreet = Text(command.AddressStreet, branch.AddressStreet);
        branch.AddressCity = Text(command.AddressCity, branch.AddressCity);
        branch.AddressPostalCode = Text(command.AddressPostalCode, branch.AddressPostalCode);
        branch.AddressCountry = command.AddressCountry.Value?.ToUpperInvariant() ?? branch.AddressCountry;
        branch.LetterheadHeaderHtml = Text(command.LetterheadHeaderHtml, branch.LetterheadHeaderHtml);
        branch.LetterheadFooterHtml = Text(command.LetterheadFooterHtml, branch.LetterheadFooterHtml);
        branch.LogoMediaId = command.LogoMediaId.Or(branch.LogoMediaId);
        branch.IsActive = command.IsActive.Value ?? branch.IsActive;
        branch.IsHeadquarters = command.IsHeadquarters.Value ?? branch.IsHeadquarters;
    }

    private static string? Text(Messaging.Optional<string?> sent, string? current)
    {
        var cleaned = string.IsNullOrWhiteSpace(sent.Value) ? null : sent.Value.Trim();
        return sent.HasValue ? cleaned : current;
    }

    private static string? Compact(string? iban) =>
        string.IsNullOrWhiteSpace(iban) ? null : string.Concat(iban.Where(static c => !char.IsWhiteSpace(c))).ToUpperInvariant();
}
