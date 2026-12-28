// <copyright file="CustomsMessageComposer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Edec;
using FatturaFacile.Application.Customs.Payloads;
using FatturaFacile.Domain.Customs;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Customs;

/// <summary>Builds the message of a declaration in the format of the channel of the company.</summary>
/// <param name="settings">The settings.</param>
/// <param name="parties">The parties of a declaration.</param>
public sealed class CustomsMessageComposer(IRepository<CustomsSettings> settings, CustomsPartyReader parties)
{
    private const string Xml = "application/xml";
    private const string Json = "application/json";

    /// <summary>Gets the settings of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The settings; the defaults when none were saved.</returns>
    public async Task<CustomsSettings> SettingsAsync(CancellationToken cancellationToken)
    {
        var found = await settings.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : new CustomsSettings();
    }

    /// <summary>Builds the message.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message.</returns>
    public Task<CustomsMessage> ComposeAsync(CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        ArgumentNullException.ThrowIfNull(lines);
        return ComposeCoreAsync(declaration, lines, cancellationToken);
    }

    private async Task<CustomsMessage> ComposeCoreAsync(CustomsDeclaration declaration, IReadOnlyList<CustomsDeclarationItem> lines, CancellationToken cancellationToken)
    {
        var setup = await SettingsAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(setup.Channel, CustomsChannels.Passar, StringComparison.Ordinal))
        {
            return new CustomsMessage(PassarPayloadBuilder.Build(declaration, lines, setup), Xml);
        }

        var consignor = await parties.ReadAsync(declaration.ConsignorContactId, cancellationToken).ConfigureAwait(false);
        var consignee = await parties.ReadAsync(declaration.ConsigneeContactId, cancellationToken).ConfigureAwait(false);
        if (string.Equals(setup.Channel, CustomsChannels.Aida, StringComparison.Ordinal))
        {
            return new CustomsMessage(AidaPayloadBuilder.Build(declaration, lines, setup, consignor, consignee), Json);
        }

        var importer = await parties.ReadAsync(declaration.ImporterContactId, cancellationToken).ConfigureAwait(false);
        return new CustomsMessage(EdecDeclarationXmlBuilder.Build(declaration, lines, setup, consignor, importer, consignee), Xml);
    }
}
