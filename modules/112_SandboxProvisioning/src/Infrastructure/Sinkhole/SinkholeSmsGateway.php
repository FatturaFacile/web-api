<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Infrastructure\Sinkhole;

use App\Contracts\Sandbox\SandboxGuard;
use App\Contracts\Sms\SmsGateway;

/**
 * Decorates the configured SMS gateway: while a sandbox tenant is active the text message is kept in the sink-hole log instead of being sent.
 */
final class SinkholeSmsGateway implements SmsGateway
{
    public function __construct(private readonly SmsGateway $inner, private readonly SandboxGuard $guard) {}

    public function send(string $to, string $message): void
    {
        if ($this->guard->isActive()) {
            $this->guard->capture('sms', $to, null, ['message' => $message]);

            return;
        }

        $this->inner->send($to, $message);
    }
}
