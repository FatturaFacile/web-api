<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Commands;

/**
 * Clones a production tenant into an isolated staging sandbox (ClonedProductionSandbox) with the personal data masked unless the administrator asked otherwise.
 */
final readonly class CloneTenantToMaskedSandboxCommand
{
    public function __construct(
        public string $sourceTenantId,
        public string $requestedByUserId,
        public bool $maskPiiOnClone = true,
        public ?int $ttlHours = null,
        public string $locale = 'it',
    ) {}
}
