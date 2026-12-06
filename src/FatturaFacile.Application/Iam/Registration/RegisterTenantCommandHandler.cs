// <copyright file="RegisterTenantCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Iam.Audit;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Application.Iam.Invitations;
using FatturaFacile.Application.Iam.Passwords;
using FatturaFacile.Application.Iam.Verification;
using FatturaFacile.Domain.Iam;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Iam.Registration;

/// <summary>
/// Handles <see cref="RegisterTenantCommand"/>: creates the tenant, the owner account and the owner membership, then
/// sends the e-mail verification message. An e-mail address that is already registered is answered exactly like a new
/// one (no account enumeration) and creates nothing.
/// </summary>
/// <param name="accounts">The account gateway used to look the address up.</param>
/// <param name="provisioner">The account creation gateway.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="memberships">The membership repository.</param>
/// <param name="issuer">The e-mail verification issuer.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RegisterTenantCommandHandler(
    IAccountGateway accounts,
    IInvitationAccountGateway provisioner,
    IRepository<Tenant> tenants,
    IRepository<TenantMembership> memberships,
    EmailVerificationIssuer issuer,
    ISecurityAuditWriter audit,
    IUnitOfWork unitOfWork) : IRequestHandler<RegisterTenantCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(RegisterTenantCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(RegisterTenantCommand request, CancellationToken cancellationToken)
    {
        var email = request.Email!.Trim().ToLowerInvariant();
        if (!PasswordPolicyEvaluator.Evaluate(request.Password, SecurityPolicyValues.Default).Valid)
        {
            throw RequestValidationException.ForField("password", "The password does not satisfy the security rules.");
        }

        if (await accounts.FindByEmailAsync(email, cancellationToken).ConfigureAwait(false) is not null)
        {
            return true;
        }

        var country = request.Country!.Trim().ToUpperInvariant();
        var company = request.CompanyName!.Trim();
        var tenant = new Tenant(company, company, country, SupportedCountries.DefaultCurrency(country));
        var taxId = request.TaxId!.Trim();
        tenant.SetFiscalIdentifiers(fiscalCode: null, vatNumber: string.Equals(country, "IT", StringComparison.Ordinal) ? taxId : null, uidNumber: string.Equals(country, "CH", StringComparison.Ordinal) ? taxId : null);
        await tenants.AddAsync(tenant, cancellationToken).ConfigureAwait(false);

        var first = request.FirstName!.Trim();
        var last = request.LastName!.Trim();
        var created = await provisioner.CreateAsync(
            new NewAccountRequest(email, $"{first} {last}", first, last, request.Password!, tenant.Id, EmailConfirmed: false),
            cancellationToken).ConfigureAwait(false);
        var userId = created.UserId ?? throw RequestValidationException.ForField("password", created.Errors.Count > 0 ? created.Errors[0] : "The account could not be created.");

        await memberships.AddAsync(new TenantMembership(tenant.Id, userId, TenantRoles.Owner), cancellationToken).ConfigureAwait(false);
        await audit.RecordAsync(new SecurityAuditRecord { EventType = SecurityAuditEvents.TenantRegistered, SubjectUserId = userId, TenantId = tenant.Id }, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var account = await accounts.FindByIdAsync(userId, cancellationToken).ConfigureAwait(false);
        if (account is not null)
        {
            await issuer.IssueAsync(account, cancellationToken).ConfigureAwait(false);
        }

        return true;
    }
}
