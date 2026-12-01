<?php

declare(strict_types=1);

namespace Modules\PagoPaEbillHub\Mail;

use Illuminate\Mail\Mailable;
use Illuminate\Mail\Mailables\Attachment;
use Illuminate\Mail\Mailables\Content;
use Illuminate\Mail\Mailables\Envelope;

/**
 * The invoice with its Swiss QR-bill payment slip, sent by e-mail when the recipient cannot (or did not) take the eBill.
 */
final class EbillQrBillFallbackMail extends Mailable
{
    public function __construct(
        public readonly string $invoiceNumber,
        public readonly string $billerName,
        public readonly string $pdfContent,
        public readonly string $pdfFilename,
        public readonly string $recipientName,
    ) {}

    public function envelope(): Envelope
    {
        return new Envelope(subject: __('pagopa_ebill_hub.fallback_mail.subject', ['number' => $this->invoiceNumber, 'biller' => $this->billerName]));
    }

    public function content(): Content
    {
        return new Content(view: 'pagopa_hub::fallback-mail', with: [
            'recipientName' => $this->recipientName,
            'invoiceNumber' => $this->invoiceNumber,
            'billerName' => $this->billerName,
        ]);
    }

    /**
     * @return array<int, Attachment>
     */
    public function attachments(): array
    {
        return [Attachment::fromData(fn (): string => $this->pdfContent, $this->pdfFilename)->withMime('application/pdf')];
    }
}
