<?php

declare(strict_types=1);

namespace Modules\CpqConfigurator\Services;

use Illuminate\Validation\ValidationException;
use Modules\CpqConfigurator\Models\CpqConfiguredInstance;
use Modules\Manufacturing\Contracts\RoutingServiceInterface;
use Modules\Manufacturing\DTOs\CreateRoutingDTO;
use Modules\Manufacturing\Models\MfgRouting;
use Modules\Manufacturing\Models\MfgWorkCenter;

/**
 * Turns the routing resolved at confirmation (the snapshot of the instance) into an active manufacturing routing of the
 * configured item: one operation per resolved step, setup and run hours converted to minutes, the work centre looked up by
 * its code. The routing is created once; later hand-offs reuse it.
 */
final class RoutingMaterializer
{
    public function __construct(private readonly RoutingServiceInterface $routings) {}

    /**
     * Returns null when the configuration has no routing step (nothing to materialise).
     */
    public function materialize(CpqConfiguredInstance $instance): ?MfgRouting
    {
        if ($instance->mfg_routing_id !== null) {
            $existing = MfgRouting::query()->find($instance->mfg_routing_id);

            if ($existing instanceof MfgRouting) {
                return $existing;
            }
        }

        /** @var list<array<string, mixed>> $steps */
        $steps = (array) ($instance->snapshot['routing'] ?? []);

        if ($steps === [] || $instance->mfg_item_id === null) {
            return null;
        }

        $tenantId = (string) $instance->tenant_id;
        $codes = array_values(array_unique(array_map('strval', array_column($steps, 'work_center'))));
        $centers = MfgWorkCenter::query()->where('tenant_id', $tenantId)->whereIn('work_center_code', $codes)->pluck('id', 'work_center_code')->all();
        $missing = array_values(array_diff($codes, array_keys($centers)));

        if ($missing !== []) {
            throw ValidationException::withMessages(['routing' => ['CPQ_CONFIGURATOR.ERR.WORK_CENTER_MISSING'], 'work_centers' => $missing]);
        }

        $operations = [];
        $sequence = 0;

        foreach ($steps as $step) {
            $sequence += 10;
            $operations[] = [
                'sequence' => $sequence,
                'operation_code' => mb_substr(strtoupper((string) $step['code']), 0, 40),
                'name' => (string) $step['operation'],
                'work_center_id' => (string) $centers[(string) $step['work_center']],
                'setup_time_minutes' => (string) round((float) $step['setup_hours'] * 60, 3),
                'run_time_minutes_per_unit' => (string) round((float) $step['run_hours'] * 60, 5),
                'labor_time_minutes_per_unit' => (string) round((float) $step['run_hours'] * 60, 2),
            ];
        }

        $routing = $this->routings->createRouting(new CreateRoutingDTO(
            tenantId: $tenantId,
            mfgItemId: (string) $instance->mfg_item_id,
            name: 'CPQ '.$instance->part_number,
            operations: $operations,
            bomId: $instance->mfg_bom_id,
            notes: 'CPQ '.$instance->configuration_hash,
        ));

        $instance->forceFill(['mfg_routing_id' => $routing->id])->save();

        return $routing;
    }
}
