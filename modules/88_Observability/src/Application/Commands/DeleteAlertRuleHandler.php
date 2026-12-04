<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Modules\Observability\Domain\Enums\IncidentStatus;

final class DeleteAlertRuleHandler
{
    /**
     * Soft-deletes the rule and resolves its open incidents (nothing would ever resolve them again).
     */
    public function handle(DeleteAlertRuleCommand $command): bool
    {
        return DB::transaction(function () use ($command): bool {
            $now = now();
            $deleted = DB::table('observability_alert_rules')->where('id', $command->id)->whereNull('deleted_at')->update(['deleted_at' => $now, 'enabled' => false, 'updated_at' => $now]);

            if ($deleted === 0) {
                return false;
            }

            DB::table('observability_alert_incidents')
                ->where('rule_id', $command->id)
                ->whereIn('status', IncidentStatus::active())
                ->update(['status' => IncidentStatus::Resolved->value, 'resolved_at' => $now, 'updated_at' => $now]);

            return true;
        });
    }
}
