<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #456 (Mod 210) — universal bank statement import engine (SWIFT MT940 / MT942, BAI2, OFX, QIF, CSV and Excel with regex rules) for banks, credit
 * cards and fintechs: the reusable import profiles (system presets have no tenant), the ordered regex rules, the audit trail of every committed file and
 * the normalized lines with the SHA-256 anti-duplication hash. Tenant isolation is the application level TenantScope (nullable tenant_id on every row;
 * null rows are global read-only reference data). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('bank_import_profiles')) {
            Schema::create('bank_import_profiles', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('bank_account_id')->nullable()->constrained('bank_accounts')->nullOnDelete();
                $table->string('code', 60);
                $table->string('name', 160);
                $table->text('description')->nullable();
                $table->string('provider_type', 20);
                $table->string('file_format', 10);
                $table->boolean('is_system_preset')->default(false);
                $table->boolean('is_active')->default(true);
                $table->json('parser_config');
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'bip_tenant_code_uq');
                $table->index(['tenant_id', 'is_active'], 'bip_tenant_active_ix');
                $table->index('bank_account_id', 'bip_account_ix');
            });
        }

        if (! Schema::hasTable('bank_regex_rules')) {
            Schema::create('bank_regex_rules', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                // Null: the rule applies to every profile of the tenant (or, for a system preset rule, to every profile that clones it).
                $table->foreignUuid('bank_import_profile_id')->nullable()->constrained('bank_import_profiles')->cascadeOnDelete();
                $table->unsignedInteger('priority')->default(100);
                $table->string('name', 160);
                $table->boolean('is_active')->default(true);
                $table->boolean('stop_on_match')->default(false);
                $table->string('match_field', 30)->default('any');
                $table->text('pattern');
                $table->json('conditions')->nullable();
                $table->string('action_type', 40);
                // Capture group number or name the extraction reads; null reads the first group, else the whole match.
                $table->string('extraction_group', 60)->nullable();
                $table->foreignUuid('target_gl_account_id')->nullable()->constrained('chart_of_accounts')->nullOnDelete();
                $table->foreignUuid('tax_code_id')->nullable()->constrained('vat_codes')->nullOnDelete();
                $table->json('booking_template')->nullable();
                $table->unsignedInteger('learned_from_count')->default(0);
                $table->boolean('is_learned')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'bank_import_profile_id', 'priority'], 'brr_scope_priority_ix');
            });
        }

        if (! Schema::hasTable('bank_statement_import_batches')) {
            Schema::create('bank_statement_import_batches', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('bank_account_id')->constrained('bank_accounts')->cascadeOnDelete();
                $table->foreignUuid('bank_import_profile_id')->nullable()->constrained('bank_import_profiles')->nullOnDelete();
                // The statement the reconciliation engine (Mod 012) created from the lines sent to its queue.
                $table->foreignUuid('bank_statement_id')->nullable()->constrained('bank_statements')->nullOnDelete();
                $table->string('file_name', 255);
                $table->char('file_hash_sha256', 64);
                $table->string('file_format', 10);
                $table->string('statement_number', 100)->nullable();
                $table->date('period_from')->nullable();
                $table->date('period_to')->nullable();
                $table->decimal('opening_balance', 19, 4)->nullable();
                $table->decimal('closing_balance', 19, 4)->nullable();
                $table->decimal('calculated_closing_balance', 19, 4)->nullable();
                $table->boolean('balance_verified')->nullable();
                $table->decimal('balance_discrepancy', 19, 4)->nullable();
                $table->char('currency', 3);
                $table->unsignedInteger('total_lines')->default(0);
                $table->unsignedInteger('imported_lines_count')->default(0);
                $table->unsignedInteger('duplicate_lines_count')->default(0);
                $table->unsignedInteger('error_lines_count')->default(0);
                $table->string('status', 30);
                $table->json('warnings')->nullable();
                $table->uuid('imported_by')->nullable();
                $table->timestamp('imported_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'bank_account_id', 'imported_at'], 'bsib_account_ix');
                $table->index(['tenant_id', 'file_hash_sha256'], 'bsib_file_hash_ix');
                $table->index(['tenant_id', 'status'], 'bsib_status_ix');
            });
        }

        if (! Schema::hasTable('imported_statement_lines')) {
            Schema::create('imported_statement_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('batch_id')->constrained('bank_statement_import_batches')->cascadeOnDelete();
                $table->foreignUuid('bank_account_id')->constrained('bank_accounts')->cascadeOnDelete();
                $table->unsignedInteger('line_number');
                $table->date('booking_date');
                $table->date('value_date')->nullable();
                $table->decimal('amount', 19, 4);
                $table->char('currency', 3);
                $table->decimal('original_amount', 19, 4)->nullable();
                $table->char('original_currency', 3)->nullable();
                $table->decimal('exchange_rate', 19, 8)->nullable();
                $table->decimal('fee_amount', 19, 4)->nullable();
                $table->text('description')->nullable();
                $table->json('structured_remittance')->nullable();
                $table->string('external_tx_ref', 100)->nullable();
                $table->string('counterparty_name', 255)->nullable();
                $table->string('counterparty_iban', 34)->nullable();
                $table->char('deduplication_hash', 64);
                $table->foreignUuid('matched_rule_id')->nullable()->constrained('bank_regex_rules')->nullOnDelete();
                $table->string('extracted_invoice_ref', 100)->nullable();
                $table->string('extracted_qr_scor_ref', 40)->nullable();
                $table->string('extracted_customer_code', 60)->nullable();
                $table->string('posting_mode', 30)->default('reconciliation_queue');
                $table->foreignUuid('target_gl_account_id')->nullable()->constrained('chart_of_accounts')->nullOnDelete();
                $table->string('reconciliation_status', 30)->default('pending');
                // The line the reconciliation engine (Mod 012) holds for this movement.
                $table->foreignUuid('reconciliation_ref_id')->nullable()->constrained('bank_statement_lines')->nullOnDelete();
                $table->text('posting_error')->nullable();
                $table->json('raw_payload')->nullable();
                $table->timestamps();
                $table->softDeletes();

                // The database enforces idempotency: a movement already imported into the account cannot be stored again.
                $table->unique(['tenant_id', 'bank_account_id', 'deduplication_hash'], 'isl_dedup_uq');
                $table->index(['tenant_id', 'batch_id', 'line_number'], 'isl_batch_ix');
                $table->index(['tenant_id', 'reconciliation_status'], 'isl_status_ix');
                $table->index('reconciliation_ref_id', 'isl_recon_ix');
            });
        }
    }

    public function down(): void
    {
        foreach (['imported_statement_lines', 'bank_statement_import_batches', 'bank_regex_rules', 'bank_import_profiles'] as $table) {
            Schema::dropIfExists($table);
        }
    }
};
