<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Queries;

/**
 * Real time provisioning progress and metadata of one environment (by id, or by one of its tenants), with the personas and the banner configuration.
 */
final readonly class GetSandboxProvisioningStatusQuery
{
    public function __construct(
        public ?string $environmentId = null,
        public ?string $tenantId = null,
        public string $locale = 'it',
        public ?string $activePersona = null,
        public bool $withTexts = true,
    ) {}
}
