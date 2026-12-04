<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Commands;

/**
 * Wipes the data changed in a sandbox and restores its initial state (the template snapshot of the demo, a fresh masked copy of the source for a clone).
 */
final readonly class ResetSandboxToCleanSeedCommand
{
    public function __construct(public string $environmentId, public ?string $tenantId = null) {}
}
