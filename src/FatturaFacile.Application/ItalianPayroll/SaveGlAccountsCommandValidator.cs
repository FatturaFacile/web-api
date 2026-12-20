// <copyright file="SaveGlAccountsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ItalianPayroll;
using FluentValidation;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Checks <see cref="SaveGlAccountsCommand"/>.</summary>
public sealed class SaveGlAccountsCommandValidator : AbstractValidator<SaveGlAccountsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveGlAccountsCommandValidator"/> class.</summary>
    public SaveGlAccountsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (!ItalianPayrollRules.RequiredList(context, command.Accounts, "accounts"))
            {
                return;
            }

            var seen = new HashSet<string>(StringComparer.Ordinal);
            for (var index = 0; index < command.Accounts!.Count; index++)
            {
                var item = command.Accounts[index];
                var roleKey = ItalianPayrollRules.ItemKey("accounts", index, "role");
                ItalianPayrollRules.RequiredIn(context, item.Role, roleKey, ItalianPayrollGlRoles.All);
                if (!string.IsNullOrEmpty(item.Role) && !seen.Add(item.Role))
                {
                    context.AddFailure(roleKey, $"The {ItalianPayrollRules.Label(roleKey)} field has a duplicate value.");
                }

                if (item.AccountId is null)
                {
                    var accountKey = ItalianPayrollRules.ItemKey("accounts", index, "account_id");
                    context.AddFailure(accountKey, $"The {ItalianPayrollRules.Label(accountKey)} field is required.");
                }
            }
        });
    }
}
