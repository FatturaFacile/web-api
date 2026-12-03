<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #279 (Mod 104) — bulk import / export and data quality: the operation ledger of every import, export, bulk update and merge, the
 * snapshots that make an operation reversible, the rows rejected by an import (source of the downloadable error report), the duplicate
 * candidates parked for review and the tenant rules of the data quality engine. Tenant isolation is the application level TenantScope
 * (nullable tenant_id on every row). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('bulk_operations')) {
            Schema::create('bulk_operations', function (Blueprint $table): void {
                $this->base($table);
                $table->uuid('user_id')->nullable();
                // import, export, bulk_update, merge
                $table->string('type', 30);
                $table->string('entity_type', 60);
                // pending, validating, processing, completed, failed, rolled_back
                $table->string('status', 30)->default('pending');
                $table->unsignedInteger('total_rows')->default(0);
                $table->unsignedInteger('processed_rows')->default(0);
                $table->unsignedInteger('success_rows')->default(0);
                $table->unsignedInteger('error_rows')->default(0);
                $table->unsignedInteger('duplicate_rows')->default(0);
                $table->string('file_disk', 40)->nullable();
                $table->string('file_path', 500)->nullable();
                $table->string('file_name', 255)->nullable();
                $table->string('output_path', 500)->nullable();
                $table->string('error_report_path', 500)->nullable();
                $table->text('failure_reason')->nullable();
                $table->json('metadata')->nullable();
                $table->timestamp('started_at')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->timestamp('rolled_back_at')->nullable();
                $this->audit($table);

                $table->index(['tenant_id', 'type', 'status']);
                $table->index(['tenant_id', 'entity_type']);
                $table->index(['tenant_id', 'created_at']);
            });
        }

        if (! Schema::hasTable('bulk_operation_snapshots')) {
            Schema::create('bulk_operation_snapshots', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('bulk_operation_id')->constrained('bulk_operations')->cascadeOnDelete();
                $table->string('entity_type', 60);
                $table->uuid('record_id');
                // created (rollback removes the record), updated (rollback restores `before`), deleted (rollback restores the record)
                $table->string('action', 20);
                // Only the columns the operation changed, not the whole record
                $table->json('before')->nullable();
                $table->json('after')->nullable();
                $table->timestamps();

                $table->index(['bulk_operation_id', 'action']);
                $table->index(['entity_type', 'record_id']);
            });
        }

        if (! Schema::hasTable('bulk_operation_errors')) {
            Schema::create('bulk_operation_errors', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('bulk_operation_id')->constrained('bulk_operations')->cascadeOnDelete();
                $table->unsignedInteger('row_number');
                $table->json('raw_values')->nullable();
                $table->json('issues');
                $table->timestamps();

                $table->index(['bulk_operation_id', 'row_number']);
            });
        }

        if (! Schema::hasTable('bulk_duplicate_reviews')) {
            Schema::create('bulk_duplicate_reviews', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('bulk_operation_id')->constrained('bulk_operations')->cascadeOnDelete();
                $table->string('entity_type', 60);
                $table->unsignedInteger('row_number');
                $table->uuid('matched_record_id')->nullable();
                $table->string('match_key', 120);
                $table->json('payload');
                // pending, merged, kept, dismissed
                $table->string('status', 20)->default('pending');
                $table->timestamp('resolved_at')->nullable();
                $table->uuid('resolved_by')->nullable();
                $this->audit($table);

                $table->index(['bulk_operation_id', 'status']);
            });
        }

        if (! Schema::hasTable('bulk_data_quality_rules')) {
            Schema::create('bulk_data_quality_rules', function (Blueprint $table): void {
                $this->base($table);
                $table->string('entity_type', 60);
                // normalization, integrity, deduplication
                $table->string('rule_type', 30);
                $table->string('rule_code', 60);
                $table->boolean('is_enabled')->default(true);
                $table->string('severity', 20)->default('warning');
                $table->json('config')->nullable();
                $this->audit($table);

                $table->unique(['tenant_id', 'entity_type', 'rule_type', 'rule_code'], 'bulk_dq_rules_unique');
            });
        }
    }

    public function down(): void
    {
        foreach (['bulk_data_quality_rules', 'bulk_duplicate_reviews', 'bulk_operation_errors', 'bulk_operation_snapshots', 'bulk_operations'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }
};
