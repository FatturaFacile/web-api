<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #264 — composite indexes for the multi-tenant access patterns of the heavy lists (tenant first, then the filter and sort columns). Every index is
 * skipped when its table or one of its columns does not exist or when an index starting with the same columns is already there, so the migration is safe
 * to run on any schema state and portable (plain B-tree indexes, SQLite and PostgreSQL).
 */
return new class extends Migration
{
    /**
     * @return array<string, list<list<string>>>
     */
    private function definitions(): array
    {
        return [
            'invoices' => [['tenant_id', 'status', 'date'], ['tenant_id', 'due_date'], ['tenant_id', 'created_at']],
            'contacts' => [['tenant_id', 'company_name'], ['tenant_id', 'last_name'], ['tenant_id', 'created_at']],
            'products' => [['tenant_id', 'sku'], ['tenant_id', 'is_active', 'name'], ['tenant_id', 'category_id']],
            'audit_logs' => [['tenant_id', 'occurred_at'], ['tenant_id', 'auditable_type', 'auditable_id'], ['tenant_id', 'event_type', 'occurred_at']],
            'notifications' => [['notifiable_type', 'notifiable_id', 'read_at'], ['notifiable_type', 'notifiable_id', 'created_at']],
            'general_ledger_entries' => [['tenant_id', 'date']],
            'journal_entries' => [['tenant_id', 'posting_date'], ['tenant_id', 'status', 'posting_date']],
            'journal_lines' => [['tenant_id', 'account_id', 'posting_date']],
            'customer_ledger_entries' => [['tenant_id', 'entry_date']],
        ];
    }

    public function up(): void
    {
        foreach ($this->definitions() as $table => $indexes) {
            if (! Schema::hasTable($table)) {
                continue;
            }

            foreach ($indexes as $columns) {
                if (! Schema::hasColumns($table, $columns) || $this->covered($table, $columns)) {
                    continue;
                }

                Schema::table($table, function (Blueprint $blueprint) use ($columns, $table): void {
                    $blueprint->index($columns, $this->name($table, $columns));
                });
            }
        }
    }

    public function down(): void
    {
        foreach ($this->definitions() as $table => $indexes) {
            if (! Schema::hasTable($table)) {
                continue;
            }

            foreach ($indexes as $columns) {
                $name = $this->name($table, $columns);

                if (Schema::hasIndex($table, $name)) {
                    Schema::table($table, fn (Blueprint $blueprint) => $blueprint->dropIndex($name));
                }
            }
        }
    }

    /**
     * @param  list<string>  $columns
     */
    private function name(string $table, array $columns): string
    {
        return 'perf_'.substr(md5($table.'|'.implode(',', $columns)), 0, 12).'_idx';
    }

    /**
     * Whether an index starting with these columns (in order) exists already.
     *
     * @param  list<string>  $columns
     */
    private function covered(string $table, array $columns): bool
    {
        foreach (Schema::getIndexes($table) as $index) {
            if (array_slice($index['columns'], 0, count($columns)) === $columns) {
                return true;
            }
        }

        return false;
    }
};
