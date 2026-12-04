<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Commands;

use Illuminate\Support\Carbon;

/**
 * Tears down every environment whose expiry has passed. With an environment id, tears down that one now (manual purge by the tenant administrator).
 */
final readonly class PurgeExpiredSandboxesCommand
{
    public function __construct(public ?Carbon $now = null, public ?string $environmentId = null) {}
}
