// <copyright file="UpsertCustomerDossierPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.BoundedContext.Dossiers;
using FluentValidation;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// The body of the "POST /api/v1/sales-bounded-context/dossiers" request, read field by field so that every type error is reported at once.
/// </summary>
public sealed class UpsertCustomerDossierPayload
{
    private readonly JsonFieldReader _reader;
    private readonly UpsertCustomerDossierCommand _command;

    private UpsertCustomerDossierPayload(JsonFieldReader reader, UpsertCustomerDossierCommand command)
    {
        _reader = reader;
        _command = command;
    }

    /// <summary>
    /// Reads the payload from a JSON body.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <returns>The payload; type errors are kept for <see cref="EnsureTypesAsync"/>.</returns>
    public static UpsertCustomerDossierPayload Parse(JsonElement body)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertCustomerDossierCommand
        {
            ParentDossierId = reader.ReadGuid(body, "parent_dossier_id"),
            ContactId = reader.ReadGuid(body, "contact_id"),
            CustomerCode = reader.ReadString(body, "customer_code"),
            CompanyName = reader.ReadString(body, "company_name"),
            HierarchyRole = reader.ReadString(body, "hierarchy_role"),
            Country = reader.ReadString(body, "country"),
            Currency = reader.ReadString(body, "currency"),
            UidNumber = reader.ReadString(body, "uid_number"),
            VatNumber = reader.ReadString(body, "vat_number"),
            FiscalCode = reader.ReadString(body, "fiscal_code"),
            SdiCode = reader.ReadString(body, "sdi_code"),
            PecEmail = reader.ReadString(body, "pec_email"),
            QrIban = reader.ReadString(body, "qr_iban"),
            Addresses = reader.ReadStructure(body, "addresses"),
            Contacts = reader.ReadStructure(body, "contacts"),
            CreditLimit = reader.ReadDecimal(body, "credit_limit"),
            CurrentExposure = reader.ReadDecimal(body, "current_exposure"),
            OverdueBalance = reader.ReadDecimal(body, "overdue_balance"),
            InsolvencyStatus = reader.ReadString(body, "insolvency_status"),
            RiskScore = reader.ReadInt(body, "risk_score"),
        };
        return new UpsertCustomerDossierPayload(reader, command);
    }

    /// <summary>
    /// Builds the command and fails with every field error at once, see <see cref="JsonFieldReader.EnsureTypesAsync{T}"/>.
    /// </summary>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public Task<UpsertCustomerDossierCommand> EnsureTypesAsync(IValidator<UpsertCustomerDossierCommand> validator, CancellationToken cancellationToken) =>
        _reader.EnsureTypesAsync(_command, validator, cancellationToken);
}
