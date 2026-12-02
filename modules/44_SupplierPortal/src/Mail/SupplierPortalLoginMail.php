<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Mail;

use Illuminate\Bus\Queueable;
use Illuminate\Mail\Mailable;
use Illuminate\Mail\Mailables\Content;
use Illuminate\Mail\Mailables\Envelope;

/**
 * The one-time code and magic link of the passwordless login of a supplier portal user, in the language of the user. The
 * kind selects the wording: login (the user asked for a code), invitation (a new user of the supplier organisation),
 * second_factor (the email code of the second factor) or enable_two_factor (confirms the email second factor). The link is
 * empty for the two factor kinds.
 */
final class SupplierPortalLoginMail extends Mailable
{
    use Queueable;

    public const string Login = 'login';

    public const string Invitation = 'invitation';

    public const string SecondFactor = 'second_factor';

    public const string EnableTwoFactor = 'enable_two_factor';

    public function __construct(
        public readonly string $code,
        public readonly string $link,
        public readonly string $recipientName,
        public readonly string $kind = self::Login,
        public readonly string $supplierName = '',
        public readonly int $expiresInMinutes = 10,
    ) {}

    /**
     * Subject of the email.
     */
    public function envelope(): Envelope
    {
        return new Envelope(subject: __("supplier_qualification.mail.{$this->kind}.subject", $this->replacements()));
    }

    /**
     * Body of the email with the code and, for logins and invitations, the magic link.
     */
    public function content(): Content
    {
        $html = '<p>'.e(__("supplier_qualification.mail.{$this->kind}.body", $this->replacements())).'</p>'
            .'<p style="font-size:24px;letter-spacing:4px"><strong>'.e($this->code).'</strong></p>';

        if ($this->link !== '') {
            $html .= '<p>'.e(__('supplier_qualification.mail.link_line')).'</p><p><a href="'.e($this->link).'">'.e($this->link).'</a></p>';
        }

        return new Content(htmlString: $html.'<p>'.e(__('supplier_qualification.mail.ignore_line')).'</p>');
    }

    /**
     * @return array<string, string>
     */
    private function replacements(): array
    {
        return ['name' => $this->recipientName, 'supplier' => $this->supplierName, 'minutes' => (string) $this->expiresInMinutes];
    }
}
