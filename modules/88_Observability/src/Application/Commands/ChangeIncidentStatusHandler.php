<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Domain\Enums\IncidentStatus;
use Modules\Observability\Status\StatusPageService;

final class ChangeIncidentStatusHandler
{
    /**
     * @return bool false when the incident does not exist or the transition is not allowed (a resolved incident stays resolved)
     */
    public function handle(ChangeIncidentStatusCommand $command): bool
    {
        $incident = DB::table('observability_alert_incidents')->where('id', $command->id)->first();

        if ($incident === null || $incident->status === IncidentStatus::Resolved->value) {
            return false;
        }

        $now = now();
        $changes = match ($command->action) {
            'acknowledge' => $incident->status === IncidentStatus::Open->value
                ? ['status' => IncidentStatus::Acknowledged->value, 'acknowledged_at' => $now, 'acknowledged_by' => $command->actor]
                : null,
            'resolve' => ['status' => IncidentStatus::Resolved->value, 'resolved_at' => $now],
            default => null,
        };

        if ($changes === null) {
            return false;
        }

        DB::table('observability_alert_incidents')->where('id', $command->id)->update($changes + ['updated_at' => $now]);
        StatusPageService::forget();

        return true;
    }
}
