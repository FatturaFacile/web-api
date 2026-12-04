<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;

final class DeleteRunbookHandler
{
    /**
     * Soft-deletes the runbook and detaches it from the rules and incidents that pointed at it.
     */
    public function handle(DeleteRunbookCommand $command): bool
    {
        return DB::transaction(function () use ($command): bool {
            $now = now();
            $deleted = DB::table('observability_runbooks')->where('id', $command->id)->whereNull('deleted_at')->update(['deleted_at' => $now, 'updated_at' => $now]);

            if ($deleted === 0) {
                return false;
            }

            DB::table('observability_alert_rules')->where('runbook_id', $command->id)->update(['runbook_id' => null, 'updated_at' => $now]);
            DB::table('observability_alert_incidents')->where('runbook_id', $command->id)->update(['runbook_id' => null, 'updated_at' => $now]);

            return true;
        });
    }
}
