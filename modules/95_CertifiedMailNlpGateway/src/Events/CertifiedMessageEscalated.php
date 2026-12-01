<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Events;

use Illuminate\Foundation\Events\Dispatchable;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;

/**
 * An act nobody took charge of was escalated to the legal / administrative managers (anti-forfeiture alert).
 */
final class CertifiedMessageEscalated
{
    use Dispatchable;

    /**
     * @param  list<string>  $userIds  the managers that were notified
     */
    public function __construct(public readonly CertifiedMessage $message, public readonly int $level, public readonly array $userIds) {}
}
