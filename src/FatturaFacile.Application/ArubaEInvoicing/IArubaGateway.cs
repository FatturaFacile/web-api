// <copyright file="IArubaGateway.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The port to the Aruba e-invoicing service; the real client and the in-process simulator both implement it.</summary>
public interface IArubaGateway
{
    /// <summary>Asks Aruba to prepare an archive with documents of invoices.</summary>
    /// <param name="request">The invoices and the documents.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the job at Aruba.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba refused the request or cannot be reached.</exception>
    public Task<string> RequestDownloadAsync(ArubaDownloadRequest request, CancellationToken cancellationToken);

    /// <summary>Reads the state of an archive job.</summary>
    /// <param name="jobId">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state, with the archive once it is ready.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaDownloadPoll> PollDownloadAsync(string jobId, CancellationToken cancellationToken);

    /// <summary>Reads a document of an invoice kept by Aruba.</summary>
    /// <param name="arubaId">The identifier of the file at Aruba.</param>
    /// <param name="direction">The direction of the invoice, see <see cref="Domain.ArubaEInvoicing.ArubaDirections"/>.</param>
    /// <param name="documentType">The document, see <see cref="Domain.ArubaEInvoicing.ArubaDownloadTypes"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when Aruba does not have it.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<byte[]?> GetInvoiceFileAsync(string arubaId, string direction, string documentType, CancellationToken cancellationToken);

    /// <summary>Sends the answer of the buyer to a received invoice.</summary>
    /// <param name="request">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The message created at Aruba.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba refused the answer or cannot be reached.</exception>
    public Task<ArubaEsitoReceipt> SubmitEsitoAsync(ArubaEsitoRequest request, CancellationToken cancellationToken);

    /// <summary>Reads the state of an answer of the buyer.</summary>
    /// <param name="messageId">The message at Aruba.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaEsitoState> GetEsitoStateAsync(string messageId, CancellationToken cancellationToken);

    /// <summary>Sends a financial communication.</summary>
    /// <param name="request">The file and its type.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The request created at Aruba.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba refused the file or cannot be reached.</exception>
    public Task<ArubaFinancialReceipt> SubmitFinancialCommunicationAsync(ArubaFinancialRequest request, CancellationToken cancellationToken);

    /// <summary>Reads the state of a financial communication.</summary>
    /// <param name="requestId">The request at Aruba.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaFinancialState> GetFinancialCommunicationStateAsync(string requestId, CancellationToken cancellationToken);

    /// <summary>Reads the proof of preservation of a financial communication.</summary>
    /// <param name="requestId">The request at Aruba.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file, or <see langword="null"/> when Aruba does not have it.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<byte[]?> GetFinancialCommunicationProofAsync(string requestId, CancellationToken cancellationToken);

    /// <summary>Searches the invoices Aruba keeps for the company.</summary>
    /// <param name="search">The filters.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A page of invoices.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaRemotePage> FindInvoicesAsync(ArubaInvoiceSearch search, CancellationToken cancellationToken);

    /// <summary>Reads the state of an invoice.</summary>
    /// <param name="arubaId">The identifier of the file at Aruba.</param>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The state, or <see langword="null"/> when Aruba does not know the invoice.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaInvoiceState?> GetInvoiceStateAsync(string arubaId, string direction, CancellationToken cancellationToken);

    /// <summary>Lists the notifications of the SDI about an invoice.</summary>
    /// <param name="arubaId">The identifier of the file at Aruba.</param>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notifications, oldest first.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<IReadOnlyList<ArubaNotificationFile>> ListNotificationsAsync(string arubaId, string direction, CancellationToken cancellationToken);

    /// <summary>Reads a notification of the SDI.</summary>
    /// <param name="direction">The direction of the invoice.</param>
    /// <param name="filename">The name of the notification file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The notification, or <see langword="null"/> when Aruba does not have it.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaNotificationFile?> GetNotificationAsync(string direction, string filename, CancellationToken cancellationToken);

    /// <summary>Hands an invoice file to Aruba, which sends it to the SDI.</summary>
    /// <param name="request">The file.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The file as Aruba stored it.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba refused the file or cannot be reached.</exception>
    public Task<ArubaUploadReceipt> UploadInvoiceAsync(ArubaUploadRequest request, CancellationToken cancellationToken);

    /// <summary>Signs in to Aruba with the credentials of a company.</summary>
    /// <param name="account">The credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome; a refusal of the credentials is a result, not an exception.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaConnectionResult> TestConnectionAsync(ArubaAccount account, CancellationToken cancellationToken);

    /// <summary>Lists the companies that are managed through the account.</summary>
    /// <param name="account">The credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The companies.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<IReadOnlyList<ArubaRemoteMulticedente>> ListMulticedentiAsync(ArubaAccount account, CancellationToken cancellationToken);

    /// <summary>Asks for the usage report of the companies of the account.</summary>
    /// <param name="account">The credentials.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The report, which may still be in preparation.</returns>
    /// <exception cref="Exceptions.UpstreamFailureException">Aruba cannot be reached.</exception>
    public Task<ArubaMulticedentiReport> GetMulticedentiReportAsync(ArubaAccount account, CancellationToken cancellationToken);
}
