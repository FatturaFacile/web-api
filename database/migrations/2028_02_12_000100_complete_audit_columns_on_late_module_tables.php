<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Framework, infrastructure and append-only tables that carry no audit stamps (the same list as the audit columns test, AuditColumnsTest).
     *
     * @var list<string>
     */
    private const EXCLUDED = [
        'migrations', 'sessions', 'cache', 'cache_locks', 'jobs', 'job_batches', 'failed_jobs',
        'personal_access_tokens', 'password_reset_tokens', 'transaction_locks', 'notifications',
        // Secret ballot and anonymous survey: nothing that could link a vote or an answer to its author.
        'assoc_ballot_votes', 'tl_survey_responses', 'tl_survey_answers',
        // Immutable and append-only audit trails, written once.
        'audit_logs', 'audit_worm_batches', 'audit_worm_batch_entries', 'preservation_audit_logs', 'ai_audit_trails',
        'core_byok_key_access_audit', 'core_cross_border_blocked_attempts', 'core_sovereignty_attestations',
        'offline_audit_entries', 'purchase_requisition_approval_logs',
        // MES integration: written by the services only, never edited or soft deleted.
        'mfg_mes_inbox', 'mfg_mes_oee_snapshot_revisions', 'mfg_mes_sync_changes', 'mfg_mes_sync_floors',
    ];

    /**
     * The tables of the modules added after the audit columns migrations (CMMS, consignment stock, currency price lists, bank import, HR dossier...)
     * were created without some of the six audit columns. Idempotent: it only adds what is missing, nullable, on both SQLite and PostgreSQL.
     */
    public function up(): void
    {
        foreach (Schema::getTableListing(schemaQualified: false) as $tableName) {
            if (in_array($tableName, self::EXCLUDED, true)) {
                continue;
            }

            $existing = Schema::getColumnListing($tableName);
            $missing = array_values(array_filter(
                ['created_at', 'updated_at', 'deleted_at', 'created_by', 'updated_by', 'deleted_by'],
                static fn (string $column): bool => ! in_array($column, $existing, true),
            ));

            if ($missing === []) {
                continue;
            }

            Schema::table($tableName, function (Blueprint $table) use ($missing): void {
                foreach ($missing as $column) {
                    if (str_ends_with($column, '_at')) {
                        $table->timestamp($column)->nullable();
                    } else {
                        $table->uuid($column)->nullable();
                    }
                }
            });
        }
    }

    public function down(): void
    {
        // Additive and nullable: dropping the columns would lose audit history.
    }
};
