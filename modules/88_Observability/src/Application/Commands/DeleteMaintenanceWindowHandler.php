<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Status\StatusPageService;

final class DeleteMaintenanceWindowHandler
{
    public function handle(DeleteMaintenanceWindowCommand $command): bool
    {
        $deleted = DB::table('observability_maintenance_windows')->where('id', $command->id)->delete();
        StatusPageService::forget();

        return $deleted > 0;
    }
}
