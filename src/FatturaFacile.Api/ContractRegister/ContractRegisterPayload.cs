// <copyright file="ContractRegisterPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.ContractRegister.Contracts;
using FatturaFacile.Application.ContractRegister.Documents;
using FatturaFacile.Application.ContractRegister.Obligations;
using FatturaFacile.Application.ContractRegister.Parties;
using FluentValidation;

namespace FatturaFacile.Api.ContractRegister;

/// <summary>
/// Reads the JSON bodies of the contract register forms, reporting values of the wrong type with the validation errors.
/// </summary>
public static class ContractRegisterPayload
{
    /// <summary>Reads a new obligation or milestone.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="contractId">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateContractObligationCommand> CreateObligationAsync(string kind, Guid contractId, JsonElement body, IValidator<CreateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new CreateContractObligationCommand(kind, contractId));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an obligation or milestone.</summary>
    /// <param name="id">The item.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateContractObligationCommand> UpdateObligationAsync(Guid id, JsonElement body, IValidator<UpdateContractObligationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithFields(reader, body, new UpdateContractObligationCommand(id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new contract.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRegisterContractCommand> CreateContractAsync(JsonElement body, IValidator<CreateRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithTerms(reader, body, new CreateRegisterContractCommand()) with
        {
            Kind = reader.ReadString(body, "kind"),
            CounterpartyId = reader.ReadGuid(body, "counterparty_id"),
            ContractNumber = reader.ReadString(body, "contract_number"),
            Title = reader.ReadString(body, "title"),
            StartDate = reader.ReadDateOnly(body, "start_date"),
            EndDate = reader.ReadDateOnly(body, "end_date"),
            ContractValue = reader.ReadDecimal(body, "contract_value"),
            Currency = reader.ReadString(body, "currency"),
            Status = reader.ReadString(body, "status"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of the terms of a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateRegisterContractTermsCommand> UpdateTermsAsync(string kind, Guid id, JsonElement body, IValidator<UpdateRegisterContractTermsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = WithTerms(reader, body, new UpdateRegisterContractTermsCommand(kind, id));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the renewal of a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RenewRegisterContractCommand> RenewAsync(string kind, Guid id, JsonElement body, IValidator<RenewRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RenewRegisterContractCommand(kind, id, reader.ReadDateOnly(body, "new_end_date"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the notice given on a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body, which may be empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GiveRegisterContractNoticeCommand> NoticeAsync(string kind, Guid id, JsonElement body, IValidator<GiveRegisterContractNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GiveRegisterContractNoticeCommand(kind, id, reader.ReadDateOnly(body, "notice_given_at"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the move of a contract to a new status.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransitionRegisterContractCommand> TransitionAsync(string kind, Guid id, JsonElement body, IValidator<TransitionRegisterContractCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransitionRegisterContractCommand(kind, id)
        {
            Status = reader.ReadString(body, "status"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a party to link to a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateContractPartyCommand> CreatePartyAsync(string kind, Guid id, JsonElement body, IValidator<CreateContractPartyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateContractPartyCommand(kind, id)
        {
            PartyType = reader.ReadString(body, "party_type"),
            PartyId = reader.ReadGuid(body, "party_id"),
            Name = reader.ReadString(body, "name"),
            Role = reader.ReadString(body, "role"),
            Email = reader.ReadString(body, "email"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the document to attach to a contract.</summary>
    /// <param name="kind">The kind of contract: customer or supplier.</param>
    /// <param name="id">The contract.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AttachContractDocumentCommand> AttachDocumentAsync(string kind, Guid id, JsonElement body, IValidator<AttachContractDocumentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AttachContractDocumentCommand(kind, id, reader.ReadGuid(body, "document_id"));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static T WithTerms<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : RegisterContractTerms =>
        command with
        {
            AutoRenew = reader.ReadBoolean(body, "auto_renew"),
            NoticePeriodDays = reader.ReadInt(body, "notice_period_days"),
            RenewalTermMonths = reader.ReadInt(body, "renewal_term_months"),
            AlertDaysBefore = reader.ReadInt(body, "alert_days_before"),
        };

    private static T WithFields<T>(JsonFieldReader reader, JsonElement body, T command)
        where T : ContractObligationFields =>
        command with
        {
            Type = reader.ReadString(body, "type"),
            Title = reader.ReadString(body, "title"),
            Description = reader.ReadString(body, "description"),
            ResponsibleParty = reader.ReadString(body, "responsible_party"),
            OwnerUserId = reader.ReadGuid(body, "owner_user_id"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Amount = reader.ReadDecimal(body, "amount"),
            Currency = reader.ReadString(body, "currency"),
            RemindDaysBefore = reader.ReadInt(body, "remind_days_before"),
        };
}
