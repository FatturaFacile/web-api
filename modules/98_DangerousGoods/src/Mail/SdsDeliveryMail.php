<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Mail;

use Illuminate\Mail\Mailable;
use Illuminate\Mail\Mailables\Attachment;
use Illuminate\Mail\Mailables\Content;
use Illuminate\Mail\Mailables\Envelope;

/**
 * The safety data sheet PDF of a product, in the language of the customer. Subject and body come from the translation store (ADR.MAIL.*).
 */
final class SdsDeliveryMail extends Mailable
{
    public function __construct(
        public readonly string $subjectLine,
        public readonly string $bodyText,
        public readonly string $fileName,
        public readonly string $content,
    ) {}

    public function envelope(): Envelope
    {
        return new Envelope(subject: $this->subjectLine);
    }

    public function content(): Content
    {
        return new Content(htmlString: '<p>'.e($this->bodyText).'</p>');
    }

    /**
     * @return array<int, Attachment>
     */
    public function attachments(): array
    {
        return [Attachment::fromData(fn (): string => $this->content, $this->fileName)->withMime('application/pdf')];
    }
}
