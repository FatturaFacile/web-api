<?php

declare(strict_types=1);

namespace Modules\AiOrchestrator\Application\Queries;

use Carbon\CarbonInterface;

/**
 * Consumption, cost and privacy telemetry of a company over a period (default: the current calendar month).
 */
final readonly class GetTenantAiTokenConsumptionAndCostQuery
{
    public function __construct(public string $tenantId, public ?CarbonInterface $from = null, public ?CarbonInterface $to = null) {}
}
