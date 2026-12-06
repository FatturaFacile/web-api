// <copyright file="ContactPersonPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Crm.Persons;
using FluentValidation;

namespace FatturaFacile.Api.Crm;

/// <summary>
/// The fields of a contact person request body, read with partial-update semantics (absent, null or value).
/// </summary>
public sealed class ContactPersonPayload
{
    private readonly JsonFieldReader _reader;
    private readonly SaveContactPersonCommand _template;

    private ContactPersonPayload(JsonFieldReader reader, SaveContactPersonCommand template)
    {
        _reader = reader;
        _template = template;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static ContactPersonPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var template = new SaveContactPersonCommand(Guid.Empty)
        {
            FirstName = reader.ReadString(body, "first_name"),
            LastName = reader.ReadString(body, "last_name"),
            JobTitle = reader.ReadString(body, "job_title"),
            Role = reader.ReadString(body, "role"),
            Email = reader.ReadString(body, "email"),
            Phone = reader.ReadString(body, "phone"),
            Mobile = reader.ReadString(body, "mobile"),
            Language = reader.ReadString(body, "language"),
            IsPrimary = reader.ReadBoolean(body, "is_primary"),
            Notes = reader.ReadString(body, "notes"),
        };
        return new ContactPersonPayload(reader, template);
    }

    /// <summary>
    /// Fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="command">The command built from this payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<SaveContactPersonCommand> EnsureTypesAsync(SaveContactPersonCommand command, IValidator<SaveContactPersonCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(command, validator, cancellationToken);

    /// <summary>
    /// Builds the save command.
    /// </summary>
    /// <param name="contactId">The contact identifier.</param>
    /// <param name="personId">The person to update, or <see langword="null"/> to create one.</param>
    /// <returns>The command.</returns>
    public SaveContactPersonCommand ToCommand(Guid contactId, Guid? personId) => _template with { ContactId = contactId, PersonId = personId };
}
