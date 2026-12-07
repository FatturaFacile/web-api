// <copyright file="CreateConsolidationAccountMappingCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Ledger.Consolidation;

/// <summary>
/// Validates <see cref="CreateConsolidationAccountMappingCommand"/> (Laravel "StoreConsolidationAccountMappingRequest"): the member must
/// belong to the group, the account is required and mapped only once per member, the group account code is required.
/// </summary>
public sealed class CreateConsolidationAccountMappingCommandValidator : AbstractValidator<CreateConsolidationAccountMappingCommand>
{
    private readonly ConsolidationMemberCheck _members;
    private readonly IRepository<ConsolidationAccountMapping> _mappings;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateConsolidationAccountMappingCommandValidator"/> class.
    /// </summary>
    /// <param name="members">The member check.</param>
    /// <param name="mappings">The group account mapping repository.</param>
    public CreateConsolidationAccountMappingCommandValidator(ConsolidationMemberCheck members, IRepository<ConsolidationAccountMapping> mappings)
    {
        _members = members;
        _mappings = mappings;
        _ = RuleFor(c => c.MemberTenantId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The member tenant id field is required.")
            .MustAsync(IsMemberAsync)
            .WithMessage(ConsolidationErrors.NotAMemberMessage)
            .OverridePropertyName("member_tenant_id");
        _ = RuleFor(c => c.AccountId)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The account id field is required.")
            .MustAsync(IsNotMappedYetAsync)
            .WithMessage(ConsolidationErrors.AccountMappedMessage)
            .OverridePropertyName("account_id");
        _ = RuleFor(c => c.GroupAccountCode)
            .Cascade(CascadeMode.Stop)
            .NotEmpty()
            .WithMessage("The group account code field is required.")
            .MaximumLength(ConsolidationGroup.CodeMaxLength)
            .WithMessage("The group account code field must not be greater than 40 characters.")
            .OverridePropertyName("group_account_code");
        _ = RuleFor(c => c.GroupAccountName)
            .MaximumLength(ConsolidationAccountMapping.NameMaxLength)
            .WithMessage("The group account name field must not be greater than 255 characters.")
            .OverridePropertyName("group_account_name");
    }

    private Task<bool> IsMemberAsync(CreateConsolidationAccountMappingCommand command, Guid? tenantId, CancellationToken cancellationToken) =>
        _members.IsMemberOrGroupMissingAsync(command.GroupId, tenantId, cancellationToken);

    private async Task<bool> IsNotMappedYetAsync(CreateConsolidationAccountMappingCommand command, Guid? accountId, CancellationToken cancellationToken) =>
        !await _mappings.AnyAsync(m => m.GroupId == command.GroupId && m.MemberTenantId == command.MemberTenantId && m.AccountId == accountId, cancellationToken).ConfigureAwait(false);
}
