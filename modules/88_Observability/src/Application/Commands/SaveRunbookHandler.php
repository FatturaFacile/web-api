<?php

declare(strict_types=1);

namespace Modules\Observability\Application\Commands;

use Illuminate\Support\Facades\DB;
use Illuminate\Support\Str;

final class SaveRunbookHandler
{
    private const array JSON_COLUMNS = ['steps', 'diagnostics', 'escalation', 'oncall'];

    /**
     * @return string|null the id of the runbook, null when the runbook to update does not exist
     */
    public function handle(SaveRunbookCommand $command): ?string
    {
        $values = array_intersect_key($command->values, array_flip(['title', 'summary', 'tenant_id']));

        foreach (self::JSON_COLUMNS as $column) {
            if (array_key_exists($column, $command->values)) {
                $values[$column] = json_encode($command->values[$column], JSON_THROW_ON_ERROR);
            }
        }

        $now = now();

        if ($command->id === null) {
            $id = (string) Str::uuid7();
            DB::table('observability_runbooks')->insert($values + ['id' => $id, 'steps' => '[]', 'created_at' => $now, 'updated_at' => $now]);

            return $id;
        }

        $updated = DB::table('observability_runbooks')->where('id', $command->id)->whereNull('deleted_at')->update($values + ['updated_at' => $now]);

        return $updated > 0 ? $command->id : null;
    }
}
