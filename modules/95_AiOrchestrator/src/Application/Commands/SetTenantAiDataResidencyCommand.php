<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Commands;

use Modules\AiOrchestrator\Domain\Enums\DataResidencyMode;

/**
 * Data residency mode of a company, applied to the routing of every capability. Refused while a capability still routes to a provider
 * the new mode does not allow.
 */
final readonly class SetTenantAiDataResidencyCommand
{
    public function __construct(public string $tenantId, public ?string $userId, public DataResidencyMode $mode) {}
}
