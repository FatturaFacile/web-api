// <copyright file="CreateRmaAuthorizationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Authorizations;

/// <summary>
/// Handles <see cref="CreateRmaAuthorizationCommand"/> (Laravel "CreateRmaRequestHandler"): the return is checked against its source
/// sale (window, warranty, lots and serial numbers, returnable quantities) and stored as requested, with its lines priced from the
/// source lines and the restocking fee of the policy on the commercial ones.
/// </summary>
/// <param name="contacts">The customers.</param>
/// <param name="sources">The loader of the source sales.</param>
/// <param name="eligibility">The eligibility rules.</param>
/// <param name="policies">The policy resolver.</param>
/// <param name="numbering">The return numbers.</param>
/// <param name="access">The approvers of the returns.</param>
/// <param name="machine">The lifecycle of the return.</param>
/// <param name="rmas">The returns.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="reader">The return reader.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The handler checks the customer, the source sale, the policy, the numbering, the lifecycle and stores the return with its lines.")]
public sealed class CreateRmaAuthorizationCommandHandler(
    IRepository<Contact> contacts,
    RmaSourceLoader sources,
    RmaEligibility eligibility,
    RmaPolicyResolver policies,
    RmaEngineNumbering numbering,
    RmaEngineApprovalAccess access,
    RmaStateMachine machine,
    IRepository<RmaAuthorization> rmas,
    IRepository<RmaAuthorizationLine> rmaLines,
    ITenantCalendar calendar,
    IDateTimeProvider clock,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    RmaAuthorizationReader reader,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateRmaAuthorizationCommand, RmaAuthorizationDto>
{
    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(CreateRmaAuthorizationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(CreateRmaAuthorizationCommand command, CancellationToken cancellationToken)
    {
        var customerId = command.CustomerId.Value!.Value;
        if (!await contacts.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw RmaEngineErrors.UnknownCustomer();
        }

        var source = await sources.FindAsync(command.SourceType.Value!, command.SourceId.Value!.Value, cancellationToken).ConfigureAwait(false)
            ?? throw RmaEngineErrors.UnknownSource();
        var legalEntityId = command.LegalEntityId.Value;
        var mayOverride = await access.IsApproverAsync(cancellationToken).ConfigureAwait(false);
        var requested = command.Lines.Value!.Select(l => l.ToRequested()).ToList();
        var checkedRma = await eligibility.ValidateAsync(source, requested, legalEntityId, customerId, command.OverrideWindow.Value == true, mayOverride, cancellationToken).ConfigureAwait(false);
        var policy = await policies.ForAsync(legalEntityId, cancellationToken).ConfigureAwait(false);

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var number = await numbering.NextAsync(today.Year, cancellationToken).ConfigureAwait(false);
        var rma = new RmaAuthorization(customerId, number, command.ReturnChannel.Value!, source.Country, source.Currency, clock.UtcNow);
        rma.AssignTenant(tenants.TenantId);
        var isInvoice = string.Equals(source.Type, RmaEngineSourceTypes.Invoice, StringComparison.Ordinal);
        rma.SetSource(isInvoice ? source.Id : null, isInvoice ? null : source.Id, legalEntityId);
        rma.Describe(command.Notes.Value, checkedRma.WindowOverridden, policy.DefaultCarrierCode);
        await rmas.AddAsync(rma, cancellationToken).ConfigureAwait(false);

        foreach (var line in checkedRma.Lines)
        {
            await rmaLines.AddAsync(NewLine(rma, line, isInvoice, policy), cancellationToken).ConfigureAwait(false);
        }

        await machine.OpenAsync(rma, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }

    private RmaAuthorizationLine NewLine(RmaAuthorization rma, CheckedRmaLine line, bool isInvoice, RmaPolicy policy)
    {
        var entity = new RmaAuthorizationLine(
            rma.Id,
            line.SourceLine.ProductId,
            line.SourceLine.Description,
            line.Request.RequestedQty,
            line.SourceLine.UnitPrice,
            line.SourceLine.TaxRate,
            line.Request.ReasonCode);
        entity.AssignTenant(tenants.TenantId);
        entity.SetSources(isInvoice ? line.SourceLine.Id : null, isInvoice ? null : line.SourceLine.Id);
        entity.SetTraceability(line.Request.LotNumber, line.Request.SerialNumber, line.LotOrSerialId, line.SupplierId);
        var fee = RmaEngineReasons.IsCommercial(line.Request.ReasonCode) ? RmaRounding.Second(policy.RestockingFeePercent) : 0m;
        entity.SetTerms(fee, line.Request.Photos.Count == 0 ? null : JsonSerializer.Serialize(line.Request.Photos));
        return entity;
    }
}
