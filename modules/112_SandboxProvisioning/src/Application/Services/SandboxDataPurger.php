<?php

declare(strict_types=1);

namespace Modules\SandboxProvisioning\Application\Services;

use Illuminate\Support\Facades\DB;
use Throwable;

/**
 * Removes the rows of a sandbox tenant from every tenant owned table (including the tables a clone leaves out), children before parents. A table that
 * refuses the delete because a foreign key still points to it is retried after the others; the passes stop when nothing more can be deleted.
 */
final class SandboxDataPurger
{
    private const int MAX_PASSES = 6;

    public function __construct(private readonly TenantTableCatalog $catalog) {}

    /**
     * @param  list<string>  $keepTables  tables whose rows stay (the sandbox tables that describe the environment)
     * @return array{rows: int, remaining_tables: list<string>}
     */
    public function purge(string $tenantId, array $keepTables = []): array
    {
        $pending = array_reverse(array_values(array_filter(
            array_column($this->catalog->tables(), 'name'),
            static fn (string $name): bool => ! in_array($name, $keepTables, true),
        )));
        $deleted = 0;

        foreach (range(1, self::MAX_PASSES) as $pass) {
            if ($pending === []) {
                break;
            }

            $failed = [];

            foreach ($pending as $table) {
                try {
                    $deleted += DB::transaction(fn (): int => DB::table($table)->where('tenant_id', $tenantId)->delete());
                } catch (Throwable) {
                    $failed[] = $table;
                }
            }

            if (count($failed) === count($pending)) {
                $pending = $failed;

                break;
            }

            $pending = $failed;
        }

        return ['rows' => $deleted, 'remaining_tables' => $pending];
    }
}
