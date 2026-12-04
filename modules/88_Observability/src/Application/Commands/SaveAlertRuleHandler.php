<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

final class SaveAlertRuleHandler
{
    private const array COLUMNS = ['name', 'metric', 'component', 'operator', 'threshold', 'window_minutes', 'severity', 'cooldown_minutes', 'consecutive_breaches', 'runbook_id', 'tenant_id', 'enabled'];

    /**
     * @return string|null the id of the rule, null when the rule to update does not exist
     */
    public function handle(SaveAlertRuleCommand $command): ?string
    {
        $values = array_intersect_key($command->values, array_flip(self::COLUMNS));

        if (array_key_exists('channels', $command->values)) {
            $values['channels'] = json_encode(array_values((array) $command->values['channels']), JSON_THROW_ON_ERROR);
        }

        $now = now();

        if ($command->id === null) {
            $id = (string) Str::uuid7();
            DB::table('observability_alert_rules')->insert($values + ['id' => $id, 'channels' => $values['channels'] ?? '[]', 'created_at' => $now, 'updated_at' => $now]);

            return $id;
        }

        $updated = DB::table('observability_alert_rules')->where('id', $command->id)->whereNull('deleted_at')->update($values + ['breach_count' => 0, 'updated_at' => $now]);

        return $updated > 0 ? $command->id : null;
    }
}
