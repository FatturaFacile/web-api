// <copyright file="ContactSuggestionExecutor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Application.Crm.Contacts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.AiCognitive.Executors;

/// <summary>
/// Creates the contact of an approved contact suggestion through the CRM command the rest of the API uses (Laravel "ErpDraftExecutor",
/// contact branch). The CRM requires the country, so a proposal without one goes back to the reviewer.
/// </summary>
/// <param name="dispatcher">The dispatcher of the draft commands.</param>
public sealed class ContactSuggestionExecutor(DraftDispatcher dispatcher) : ISuggestionExecutor
{
    /// <summary>The type of the record that is created.</summary>
    public const string EntityType = "contacts";

    private static readonly string[] Types = [ContactTypes.Customer, ContactTypes.Supplier];

    /// <inheritdoc/>
    public bool Supports(string kind) => string.Equals(kind, SuggestionKinds.Contact, StringComparison.Ordinal);

    /// <inheritdoc/>
    public Task<SuggestionOutcome> ExecuteAsync(string kind, JsonObject payload, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payload);
        return ExecuteCoreAsync(payload, cancellationToken);
    }

    private async Task<SuggestionOutcome> ExecuteCoreAsync(JsonObject payload, CancellationToken cancellationToken)
    {
        var reader = new DraftReader(payload);
        var type = reader.Choice("type", Types) ?? ContactTypes.Customer;
        var companyName = reader.Text("company_name", 255);
        var firstName = reader.Text("first_name", 100);
        var lastName = reader.Text("last_name", 100);
        var email = reader.Email("email", 255);
        var phone = reader.Text("phone", 40);
        var vatNumber = reader.Text("vat_number", 40);
        var country = reader.TwoLetters("country");
        reader.RequiredWithout("company_name", "last_name");
        reader.RequiredWithout("last_name", "company_name");
        if (country is null)
        {
            reader.Report("The country field is required.");
        }

        reader.Complete();
        var command = new SaveContactCommand
        {
            Type = new Optional<string?>(type),
            Country = new Optional<string?>(country),
            LegalType = new Optional<string?>(companyName is null ? LegalTypes.Person : LegalTypes.Company),
            CompanyName = new Optional<string?>(companyName),
            FirstName = new Optional<string?>(firstName),
            LastName = new Optional<string?>(lastName),
            Email = new Optional<string?>(email),
            Phone = new Optional<string?>(phone),
            VatNumber = new Optional<string?>(vatNumber),
        };
        var contact = await dispatcher.CreateAsync(command, cancellationToken).ConfigureAwait(false);
        return new SuggestionOutcome(EntityType, contact.Id);
    }
}
