<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Status\StatusPageService;

final class UpdateSloObjectiveHandler
{
    public function handle(UpdateSloObjectiveCommand $command): void
    {
        $values = array_intersect_key($command->values, array_flip(['availability_target', 'latency_target_ms', 'latency_compliance_target', 'window_days']));
        $now = now();

        if (DB::table('observability_slo_objectives')->where('component', $command->component)->exists()) {
            DB::table('observability_slo_objectives')->where('component', $command->component)->update($values + ['updated_at' => $now]);
        } else {
            DB::table('observability_slo_objectives')->insert($values + ['id' => (string) Str::uuid7(), 'tenant_id' => null, 'component' => $command->component, 'created_at' => $now, 'updated_at' => $now]);
        }

        StatusPageService::forget();
    }
}
