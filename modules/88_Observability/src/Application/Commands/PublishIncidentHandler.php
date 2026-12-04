<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Status\StatusPageService;

final class PublishIncidentHandler
{
    /**
     * @return bool false when the incident does not exist or belongs to one tenant (never public, its data is that tenant only)
     */
    public function handle(PublishIncidentCommand $command): bool
    {
        $incident = DB::table('observability_alert_incidents')->where('id', $command->id)->first();

        if ($incident === null || ($command->public && $incident->tenant_id !== null)) {
            return false;
        }

        DB::table('observability_alert_incidents')->where('id', $command->id)->update([
            'is_public' => $command->public,
            'public_title' => $command->title,
            'public_message' => $command->message,
            'updated_at' => now(),
        ]);
        StatusPageService::forget();

        return true;
    }
}
