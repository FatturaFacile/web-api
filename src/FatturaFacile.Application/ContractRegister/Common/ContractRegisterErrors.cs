// <copyright file="ContractRegisterErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// The errors of the contract register: the obligations, the milestones and the alerts of the contracts.
/// </summary>
public static class ContractRegisterErrors
{
    /// <summary>The code of an obligation that does not exist.</summary>
    public const string ObligationNotFoundCode = "contract_register_obligation_not_found";

    /// <summary>The code of an alert that does not exist.</summary>
    public const string AlertNotFoundCode = "contract_register_alert_not_found";

    /// <summary>The code of an obligation that is changed although it is closed.</summary>
    public const string ObligationLockedCode = "contract_register_obligation_locked";

    /// <summary>The code of an obligation that is deleted although it is closed.</summary>
    public const string ObligationClosedCode = "contract_register_obligation_closed";

    /// <summary>The code of an obligation that is closed twice.</summary>
    public const string ObligationAlreadyCode = "contract_register_obligation_already";

    /// <summary>The code of an obligation added to a contract that ended.</summary>
    public const string ContractEndedCode = "contract_register_contract_ended";

    /// <summary>The code of an owner who is not a member of the company.</summary>
    public const string OwnerInvalidCode = "contract_register_owner_invalid";

    /// <summary>The code of a contract held by an approval workflow.</summary>
    public const string LockedByWorkflowCode = "contract_register_locked_by_workflow";

    /// <summary>The code of a contract whose stored status is outside the lifecycle.</summary>
    public const string StatusOutsideCode = "contract_register_status_outside";

    /// <summary>The code of a move the lifecycle does not allow.</summary>
    public const string TransitionInvalidCode = "contract_register_transition_invalid";

    /// <summary>The code of a contract activated after its end date.</summary>
    public const string EndDatePassedCode = "contract_register_end_date_passed";

    /// <summary>The code of a contract that cannot be renewed in its status.</summary>
    public const string RenewStatusCode = "contract_register_renew_status";

    /// <summary>The code of a renewal without a term and without a new end date.</summary>
    public const string RenewNoTermCode = "contract_register_renew_no_term";

    /// <summary>The code of a renewal that does not move the end date forward.</summary>
    public const string RenewEndAfterCode = "contract_register_renew_end_after";

    /// <summary>The code of a party that holds a role already.</summary>
    public const string PartyRoleExistsCode = "contract_register_party_role_exists";

    /// <summary>The code of a party that does not exist on the contract.</summary>
    public const string PartyNotFoundCode = "contract_register_party_not_found";

    /// <summary>The code of a document that is not attached to the contract.</summary>
    public const string DocumentNotFoundCode = "contract_register_document_not_found";

    /// <summary>The code of a customer contract, which the API cannot create yet.</summary>
    public const string CustomerPendingCode = "contract_register_customer_pending";

    /// <summary>The code of a document that the document library does not know.</summary>
    public const string DocumentInvalidCode = "contract_register_document_invalid";

    /// <summary>The code of a termination by a person who may not terminate.</summary>
    public const string TerminateForbiddenCode = "contract_register_terminate_forbidden";

    /// <summary>Gets the error of an obligation that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException ObligationNotFound() => new(ObligationNotFoundCode, "The obligation does not exist.", parameters: null);

    /// <summary>Gets the error of an alert that does not exist in the company.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException AlertNotFound() => new(AlertNotFoundCode, "The alert does not exist.", parameters: null);

    /// <summary>Gets the error of an obligation that is closed and so cannot be changed.</summary>
    /// <param name="status">The state of the obligation.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException ObligationLocked(string status) =>
        new(ObligationLockedCode, $"The item is {status} and can no longer be changed.", Parameters("status", status));

    /// <summary>Gets the error of an obligation that is closed and so cannot be deleted.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException ObligationClosed() =>
        new(ObligationClosedCode, "A closed item stays on record and cannot be deleted.");

    /// <summary>Gets the error of an obligation that is closed already.</summary>
    /// <param name="status">The state of the obligation.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException ObligationAlready(string status) =>
        new(ObligationAlreadyCode, $"The item is already {status}.", Parameters("status", status));

    /// <summary>Gets the error of a contract that ended and takes no new items.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException ContractEnded() =>
        new(ContractEndedCode, "A terminated contract takes no new obligations or milestones.");

    /// <summary>Gets the error of an owner who is not a member of the company.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException OwnerInvalid() =>
        new(OwnerInvalidCode, "owner_user_id", "The selected owner user id is invalid.");

    /// <summary>Gets the error of a contract held by an approval workflow.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException LockedByWorkflow() =>
        new(LockedByWorkflowCode, "This contract is locked by an approval workflow: its status changes when the workflow ends.");

    /// <summary>Gets the error of a contract whose status is outside the lifecycle.</summary>
    /// <param name="status">The stored status.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException StatusOutside(string status) =>
        new(StatusOutsideCode, $"The status [{status}] is outside the contract lifecycle and cannot be changed from here.", Parameters("status", status));

    /// <summary>Gets the error of a move the lifecycle does not allow.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The wanted status.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException TransitionInvalid(string from, string to) =>
        new(TransitionInvalidCode, $"A contract cannot go from {from} to {to}.", new Dictionary<string, object?>(StringComparer.Ordinal) { ["from"] = from, ["to"] = to });

    /// <summary>Gets the error of a contract activated after its end date.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException EndDatePassed() =>
        new(EndDatePassedCode, "The end date of this contract has passed: renew it with a new end date instead of activating it.");

    /// <summary>Gets the error of a contract that cannot be renewed in its status.</summary>
    /// <param name="status">The status.</param>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException RenewStatus(string status) =>
        new(RenewStatusCode, $"A contract in status {status} cannot be renewed.", Parameters("status", status));

    /// <summary>Gets the error of a renewal without a term and without a new end date.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException RenewNoTerm() =>
        new(RenewNoTermCode, "This contract has no renewal term: state the new end date.");

    /// <summary>Gets the error of a renewal that does not move the end date forward.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException RenewEndAfter() =>
        new(RenewEndAfterCode, "The new end date must be after the current end date.");

    /// <summary>Gets the error of a party that holds the role already.</summary>
    /// <returns>The exception (HTTP 409).</returns>
    public static ConflictException PartyRoleExists() =>
        new(PartyRoleExistsCode, "This party already holds this role on the contract.");

    /// <summary>Gets the error of a party that does not exist on the contract.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException PartyNotFound() => new(PartyNotFoundCode, "The party does not exist.", parameters: null);

    /// <summary>Gets the error of a document that is not attached to the contract.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException DocumentNotFound() => new(DocumentNotFoundCode, "The document is not attached to the contract.", parameters: null);

    /// <summary>Gets the error of a customer contract, which cannot be created until service management is ported.</summary>
    /// <returns>The exception (HTTP 404).</returns>
    public static EntityNotFoundException CustomerPending() =>
        new(CustomerPendingCode, "Customer contracts are not available in this API yet.", parameters: null);

    /// <summary>Gets the error of a termination by a person who may not terminate.</summary>
    /// <returns>The exception (HTTP 403).</returns>
    public static ForbiddenAccessException TerminateForbidden() =>
        new(TerminateForbiddenCode, "Only owners, administrators, accountants and the manager of that kind of contract can terminate a contract.");

    /// <summary>Gets the error of a document that is not known to the document library.</summary>
    /// <returns>The exception (HTTP 422).</returns>
    public static FieldRuleViolationException DocumentInvalid() =>
        new(DocumentInvalidCode, "document_id", "The selected document id is invalid.");

    private static Dictionary<string, object?> Parameters(string name, string? value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
