<?php

declare(strict_types=1);

namespace Modules\PoolWellness\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Carbon;
use Modules\PoolWellness\Domain\Enums\ReadingSource;
use Modules\PoolWellness\Models\WaterChemistryLog;

/**
 * Stores an evaluated water sample (the output of EvaluatePoolWaterChemistryAndCalculateDosingAction) as a chemistry log.
 */
final class ChemistryLogRecorder
{
    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @param  array<string, mixed>  $evaluation
     */
    public function record(
        string $installationId,
        array $evaluation,
        ReadingSource $source,
        ?Carbon $loggedAt = null,
        ?string $visitId = null,
        ?string $deviceId = null,
        ?string $notes = null,
        ?string $operatorId = null,
    ): WaterChemistryLog {
        /** @var array<string, float|null> $readings */
        $readings = $evaluation['readings'];
        /** @var array{value: float, ph_saturation: float, state: string}|null $lsi */
        $lsi = $evaluation['lsi'];
        /** @var array{status: string} $compliance */
        $compliance = $evaluation['compliance'];

        return WaterChemistryLog::query()->create(array_merge($readings, [
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'installation_id' => $installationId,
            'visit_id' => $visitId,
            'logged_at' => $loggedAt ?? now(),
            'source' => $source->value,
            'device_id' => $deviceId,
            'tds_estimated' => (bool) $evaluation['tds_estimated'],
            'lsi_value' => $lsi['value'] ?? null,
            'ph_saturation' => $lsi['ph_saturation'] ?? null,
            'lsi_state' => $lsi['state'] ?? null,
            'compliance_status' => $compliance['status'],
            'standard_profile' => $evaluation['standard_profile'],
            'evaluation' => $evaluation,
            'operator_id' => $operatorId,
            'notes' => $notes,
        ]));
    }
}
