// <copyright file="PublishPayslipCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Mobile.Common;
using FatturaFacile.Application.Platform.Access;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.ValueObjects;
using MediatR;

namespace FatturaFacile.Application.Mobile.Payslips;

/// <summary>
/// Handles <see cref="PublishPayslipCommand"/>: the PDF goes to the private file store, the document to the drawer of the employee,
/// who is notified by push in the language of their profile. The employee must be a member of the company (422 "user_id").
/// </summary>
/// <param name="documents">The documents.</param>
/// <param name="memberships">The members of the companies.</param>
/// <param name="users">The user directory.</param>
/// <param name="files">The file store.</param>
/// <param name="push">The push service.</param>
/// <param name="translator">The translator of the push title.</param>
/// <param name="tenant">The current company.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PublishPayslipCommandHandler(
    IRepository<PayslipDocument> documents,
    IRepository<TenantMembership> memberships,
    IUserDirectory users,
    IPayslipFileStore files,
    MobilePushService push,
    ITranslator translator,
    ITenantProvider tenant,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<PublishPayslipCommand, PayslipDocumentDto>
{
    /// <summary>The code of the problem of an employee that is not a member of the company.</summary>
    public const string UnknownUserCode = "user_not_found";

    /// <summary>The translation key of the title of the push that announces a new document.</summary>
    public const string PushTitleKey = "mobile.messages.document_available";

    /// <inheritdoc/>
    public Task<PayslipDocumentDto> Handle(PublishPayslipCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PayslipDocumentDto> HandleCoreAsync(PublishPayslipCommand request, CancellationToken cancellationToken)
    {
        var userId = request.UserId!.Value;
        var tenantId = tenant.TenantId;
        if (!await memberships.AnyAsync(m => m.UserId == userId && m.TenantId == tenantId, cancellationToken).ConfigureAwait(false))
        {
            throw new FieldRuleViolationException(UnknownUserCode, "user_id", "The selected user id is invalid.");
        }

        var document = new PayslipDocument
        {
            UserId = userId,
            DocumentType = request.DocumentType!,
            PeriodYear = request.PeriodYear!.Value,
            PeriodMonth = request.PeriodMonth,
            Title = request.Title!,
            Country = request.Country,
            PublishedAt = clock.UtcNow,
        };
        document.FilePath = $"{tenantId:N}/{userId:N}/{document.Id:N}.pdf";
        await files.SaveAsync(document.FilePath, request.File!.Value, cancellationToken).ConfigureAwait(false);
        await documents.AddAsync(document, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        var info = await users.FindAsync(userId, cancellationToken).ConfigureAwait(false);
        var data = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            ["type"] = "document_published",
            ["document_id"] = document.Id.ToString("D", CultureInfo.InvariantCulture),
            ["document_type"] = document.DocumentType,
        };
        var locale = LocaleCode.ResolveBestMatch(info?.Locale) ?? LocaleCode.English;
        var title = await translator.TranslateAsync(PushTitleKey, locale, parameters: null, cancellationToken).ConfigureAwait(false) ?? "New document available";
        _ = await push.SendToUserAsync(userId, new MobilePushMessage(title, document.Title, data), cancellationToken).ConfigureAwait(false);
        return PayslipDocumentDto.From(document);
    }
}
