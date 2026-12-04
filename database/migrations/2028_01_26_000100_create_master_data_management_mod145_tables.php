<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\DB;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #391 (Mod 145) — Master Data Management: certified registry metadata on the business partner (`contacts`), the persistent
 * deduplication review queue and the audit record of every partner merge.
 *
 * The identifiers the registries certify already live on the partner (`vat_number`, `uid_number`, `fiscal_code`, `sdi_code`, `pec`), so only the
 * registry metadata and the search columns are new. Dialect-agnostic (SQLite and PostgreSQL): JSON columns, plain B-tree indexes. On PostgreSQL only,
 * `pg_trgm` and `fuzzystrmatch` are enabled idempotently and a GIN trigram index backs the fuzzy name search; every other engine scores candidates
 * with the application level trigram/phonetic engine, which yields the same ranking.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->enablePostgresExtensions();

        $this->extendContacts();

        if (! Schema::hasTable('master_data_deduplication_candidates')) {
            Schema::create('master_data_deduplication_candidates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
                $table->uuid('existing_partner_id');
                $table->uuid('other_partner_id')->nullable();
                $table->json('incoming_partner_payload');
                $table->decimal('similarity_score_percentage', 5, 2);
                $table->json('match_reasons');
                $table->string('source', 30)->default('batch_scan');
                $table->string('resolution_action', 20)->default('Pending');
                $table->uuid('resolved_by_user_id')->nullable();
                $table->timestamp('resolved_at')->nullable();
                $table->timestamps();

                $table->index(['tenant_id', 'resolution_action', 'similarity_score_percentage'], 'mdm_cand_tenant_state_score_idx');
                $table->index(['tenant_id', 'existing_partner_id'], 'mdm_cand_tenant_existing_idx');
                $table->index(['tenant_id', 'other_partner_id'], 'mdm_cand_tenant_other_idx');
            });
        }

        if (! Schema::hasTable('partner_merge_audit_records')) {
            Schema::create('partner_merge_audit_records', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->constrained('tenants')->cascadeOnDelete();
                $table->uuid('survivor_partner_id');
                $table->uuid('absorbed_partner_id');
                $table->json('absorbed_partner_snapshot');
                $table->json('field_resolution_map');
                $table->unsignedInteger('reassigned_invoices_count')->default(0);
                $table->unsignedInteger('reassigned_orders_count')->default(0);
                $table->unsignedInteger('reassigned_ledger_entries_count')->default(0);
                $table->json('reassigned_relations_summary');
                $table->uuid('executed_by_user_id')->nullable();
                $table->timestamp('created_at')->nullable();

                $table->index(['tenant_id', 'survivor_partner_id'], 'mdm_audit_tenant_survivor_idx');
                $table->index(['tenant_id', 'absorbed_partner_id'], 'mdm_audit_tenant_absorbed_idx');
                $table->index(['tenant_id', 'created_at'], 'mdm_audit_tenant_created_idx');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('partner_merge_audit_records');
        Schema::dropIfExists('master_data_deduplication_candidates');

        if (Schema::hasTable('contacts')) {
            $indexes = ['contacts_mdm_name_idx', 'contacts_mdm_phonetic_idx', 'contacts_mdm_vat_idx', 'contacts_mdm_uid_idx', 'contacts_mdm_phone_idx', 'contacts_mdm_merged_idx'];
            Schema::table('contacts', function (Blueprint $table) use ($indexes): void {
                foreach ($indexes as $index) {
                    if (Schema::hasIndex('contacts', $index)) {
                        $table->dropIndex($index);
                    }
                }
            });

            $columns = array_values(array_filter(
                ['registry_source', 'rea_number_province', 'share_capital', 'legal_form', 'vat_active_status', 'registry_last_verified_at', 'normalized_legal_name', 'phonetic_code', 'normalized_phone', 'email_domain', 'merged_into_partner_id'],
                static fn (string $column): bool => Schema::hasColumn('contacts', $column),
            ));
            if ($columns !== []) {
                Schema::table('contacts', fn (Blueprint $table) => $table->dropColumn($columns));
            }
        }
    }

    private function enablePostgresExtensions(): void
    {
        if (DB::getDriverName() !== 'pgsql') {
            return;
        }

        DB::statement('CREATE EXTENSION IF NOT EXISTS pg_trgm');
        DB::statement('CREATE EXTENSION IF NOT EXISTS fuzzystrmatch');
    }

    private function extendContacts(): void
    {
        if (! Schema::hasTable('contacts')) {
            return;
        }

        Schema::table('contacts', function (Blueprint $table): void {
            $additions = [
                'registry_source' => fn () => $table->string('registry_source', 40)->nullable(),
                'rea_number_province' => fn () => $table->string('rea_number_province', 40)->nullable(),
                'share_capital' => fn () => $table->decimal('share_capital', 16, 2)->nullable(),
                'legal_form' => fn () => $table->string('legal_form', 30)->nullable(),
                'vat_active_status' => fn () => $table->string('vat_active_status', 20)->nullable(),
                'registry_last_verified_at' => fn () => $table->timestamp('registry_last_verified_at')->nullable(),
                'normalized_legal_name' => fn () => $table->string('normalized_legal_name', 255)->nullable(),
                'phonetic_code' => fn () => $table->string('phonetic_code', 120)->nullable(),
                'normalized_phone' => fn () => $table->string('normalized_phone', 30)->nullable(),
                'email_domain' => fn () => $table->string('email_domain', 190)->nullable(),
                'merged_into_partner_id' => fn () => $table->uuid('merged_into_partner_id')->nullable(),
            ];

            foreach ($additions as $column => $add) {
                if (! Schema::hasColumn('contacts', $column)) {
                    $add();
                }
            }
        });

        Schema::table('contacts', function (Blueprint $table): void {
            $indexes = [
                'contacts_mdm_name_idx' => ['tenant_id', 'normalized_legal_name'],
                'contacts_mdm_phonetic_idx' => ['tenant_id', 'phonetic_code'],
                'contacts_mdm_vat_idx' => ['tenant_id', 'vat_number'],
                'contacts_mdm_uid_idx' => ['tenant_id', 'uid_number'],
                'contacts_mdm_phone_idx' => ['tenant_id', 'normalized_phone'],
                'contacts_mdm_merged_idx' => ['tenant_id', 'merged_into_partner_id'],
            ];

            foreach ($indexes as $name => $columns) {
                if (! Schema::hasIndex('contacts', $name)) {
                    $table->index($columns, $name);
                }
            }
        });

        if (DB::getDriverName() === 'pgsql') {
            DB::statement('CREATE INDEX IF NOT EXISTS contacts_mdm_name_trgm_idx ON contacts USING gin (normalized_legal_name gin_trgm_ops)');
            DB::statement('CREATE INDEX IF NOT EXISTS contacts_mdm_email_domain_trgm_idx ON contacts USING gin (email_domain gin_trgm_ops)');
            DB::statement('CREATE INDEX IF NOT EXISTS contacts_mdm_dmetaphone_idx ON contacts (dmetaphone(normalized_legal_name))');
        }
    }
};
