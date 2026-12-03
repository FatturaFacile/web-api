<?php

declare(strict_types=1);

namespace Modules\CertifiedMailNlpGateway\Events;

use Illuminate\Foundation\Events\Dispatchable;
use Modules\CertifiedMailNlpGateway\Models\CertifiedMessage;

/**
 * A certified message was stored, analyzed and (when possible) matched to an ERP record.
 */
final class CertifiedMessageReceived
{
    use Dispatchable;

    public function __construct(public readonly CertifiedMessage $message) {}
}
