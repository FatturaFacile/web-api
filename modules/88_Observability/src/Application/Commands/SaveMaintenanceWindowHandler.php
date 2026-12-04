<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;
use Modules\Observability\Status\StatusPageService;

final class SaveMaintenanceWindowHandler
{
    /**
     * @return string|null the id of the window, null when the window to update does not exist
     */
    public function handle(SaveMaintenanceWindowCommand $command): ?string
    {
        $values = array_intersect_key($command->values, array_flip(['title', 'message', 'starts_at', 'ends_at']));

        if (array_key_exists('components', $command->values)) {
            $values['components'] = json_encode(array_values((array) $command->values['components']), JSON_THROW_ON_ERROR);
        }

        $now = now();

        if ($command->id === null) {
            $id = (string) Str::uuid7();
            DB::table('observability_maintenance_windows')->insert($values + ['id' => $id, 'tenant_id' => null, 'created_at' => $now, 'updated_at' => $now]);
            StatusPageService::forget();

            return $id;
        }

        $updated = DB::table('observability_maintenance_windows')->where('id', $command->id)->update($values + ['updated_at' => $now]);
        StatusPageService::forget();

        return $updated > 0 ? $command->id : null;
    }
}
