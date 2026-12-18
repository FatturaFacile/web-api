// <copyright file="HrFileResults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Documents;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Net.Http.Headers;

namespace FatturaFacile.Api.HumanResources;

/// <summary>Sends the files of the personnel records.</summary>
public static class HrFileResults
{
    /// <summary>Sends a file, without content sniffing.</summary>
    /// <param name="controller">The controller.</param>
    /// <param name="file">The file.</param>
    /// <param name="inline">Show a PDF or image in the browser instead of saving it.</param>
    /// <returns>The result.</returns>
    public static IActionResult HrFile(this ControllerBase controller, EmployeeDocumentContent file, bool inline)
    {
        ArgumentNullException.ThrowIfNull(controller);
        ArgumentNullException.ThrowIfNull(file);
        controller.Response.Headers.XContentTypeOptions = "nosniff";
        if (inline && (string.Equals(file.ContentType, "application/pdf", StringComparison.Ordinal) || file.ContentType.StartsWith("image/", StringComparison.Ordinal)))
        {
            var disposition = new ContentDispositionHeaderValue("inline");
            disposition.SetHttpFileName(file.FileName);
            controller.Response.Headers.ContentDisposition = disposition.ToString();
            return controller.File(file.Content.ToArray(), file.ContentType);
        }

        return controller.File(file.Content.ToArray(), file.ContentType, file.FileName);
    }
}
