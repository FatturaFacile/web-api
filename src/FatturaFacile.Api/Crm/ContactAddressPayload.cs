// <copyright file="ContactAddressPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Crm.Addresses;
using FluentValidation;

namespace FatturaFacile.Api.Crm;

/// <summary>
/// The fields of a contact address request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class ContactAddressPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveContactAddressCommand _template;

    private ContactAddressPayload(JsonFieldReader reader, SaveContactAddressCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ContactAddressPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveContactAddressCommand(Guid.Empty)
        {
            Type = reader.ReadString(body, "type"),
            Label = reader.ReadString(body, "label"),
            RecipientName = reader.ReadString(body, "recipient_name"),
            Street = reader.ReadString(body, "street"),
            HouseNumber = reader.ReadString(body, "house_number"),
            PostalCode = reader.ReadString(body, "postal_code"),
            City = reader.ReadString(body, "city"),
            StateCanton = reader.ReadString(body, "state_canton"),
            Country = reader.ReadString(body, "country"),
            IsDefault = reader.ReadBoolean(body, "is_default"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new ContactAddressPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveContactAddressCommand> EnsureTypesAsync(SaveContactAddressCommand command, IValidator<SaveContactAddressCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="contactId">The contact identifier.</param>
    /// <param name="addressId">The address to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveContactAddressCommand ToCommand(Guid contactId, Guid? addressId) => _template with { ContactId = contactId, AddressId = addressId };
}
