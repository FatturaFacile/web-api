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

    private static Dictionary<string, object?> Parameters(string name, string? value) =>
        new(StringComparer.Ordinal) { [name] = value };
}
