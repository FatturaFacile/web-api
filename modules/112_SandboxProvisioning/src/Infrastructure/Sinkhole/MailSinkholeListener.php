<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Infrastructure\Sinkhole;

use App\Contracts\Sandbox\SandboxGuard;
use Illuminate\Mail\Events\MessageSending;
use Symfony\Component\Mime\Address;

/**
 * Cancels every e-mail sent while a sandbox tenant is active, or addressed only to persona users of a sandbox (the .invalid domain), and keeps what would
 * have been sent in the sink-hole log. Returning false from a MessageSending listener makes the mailer drop the message.
 */
final class MailSinkholeListener
{
    public function __construct(private readonly SandboxGuard $guard) {}

    public function handle(MessageSending $event): ?bool
    {
        $message = $event->message;
        $recipients = array_map(static fn (Address $address): string => $address->getAddress(), [...$message->getTo(), ...$message->getCc(), ...$message->getBcc()]);
        $domain = '@'.config('sandbox_demo.persona_email_domain', 'sandbox.invalid');
        $onlyPersonas = $recipients !== [] && count(array_filter($recipients, static fn (string $address): bool => str_ends_with(strtolower($address), $domain))) === count($recipients);

        if (! $this->guard->isActive() && ! $onlyPersonas) {
            return null;
        }

        $html = $message->getHtmlBody();
        $text = $message->getTextBody();

        $this->guard->capture('email', implode(', ', $recipients), $message->getSubject(), [
            'from' => array_map(static fn (Address $address): string => $address->getAddress(), $message->getFrom()),
            'to' => $recipients,
            'html' => is_string($html) ? mb_substr($html, 0, 20000) : null,
            'text' => is_string($text) ? mb_substr($text, 0, 20000) : null,
            'attachments' => count($message->getAttachments()),
        ]);

        return false;
    }
}
