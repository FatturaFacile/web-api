<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #606 (Mod 360) — official statistical surveys UST/BFS (Switzerland) and ISTAT (Italy): the survey obligations with their statutory deadlines, the
 * account / payroll / sales mapping rules (global system defaults carry a null tenant), the declaration runs with the plausibility report and the
 * generated file, and the computed questionnaire field values with their drill-down lineage. Tenant isolation is the application level TenantScope
 * (nullable tenant_id on every row; null rows are global read-only reference data). Dialect-agnostic (SQLite and PostgreSQL): JSON is stored in json
 * columns, no engine specific column types. The hospitality stay gets the nullable guest country of residence that the HESTA survey requires.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('stat_survey_obligations')) {
            Schema::create('stat_survey_obligations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('legal_entity_id')->nullable();
                $table->string('authority', 20);
                $table->string('survey_code', 30);
                $table->string('periodicity', 30);
                $table->unsignedSmallInteger('reference_year');
                $table->string('reference_period', 20);
                $table->date('mandatory_deadline');
                $table->boolean('is_sanctionable')->default(false);
                $table->string('status', 30)->default('PENDING');
                $table->text('notes')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'authority', 'reference_year'], 'stat_obl_tenant_auth_year_idx');
                $table->index(['tenant_id', 'status', 'mandatory_deadline'], 'stat_obl_tenant_status_deadline_idx');
                $table->index(['tenant_id', 'survey_code', 'reference_period'], 'stat_obl_tenant_survey_period_idx');
            });
        }

        if (! Schema::hasTable('stat_account_mapping_rules')) {
            Schema::create('stat_account_mapping_rules', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('authority', 20);
                $table->string('survey_code', 30);
                $table->string('section_code', 60);
                $table->string('field_code', 80);
                $table->string('source_domain', 40);
                $table->json('source_filter_criteria')->nullable();
                $table->string('aggregation_method', 30);
                $table->string('rounding_rule', 30);
                $table->smallInteger('sign_multiplier')->default(1);
                $table->boolean('is_system_default')->default(false);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'survey_code', 'field_code'], 'stat_map_tenant_survey_field_idx');
                $table->index(['authority', 'survey_code'], 'stat_map_authority_survey_idx');
            });
        }

        if (! Schema::hasTable('stat_survey_declaration_runs')) {
            Schema::create('stat_survey_declaration_runs', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('obligation_id')->constrained('stat_survey_obligations')->cascadeOnDelete();
                $table->unsignedInteger('run_number');
                $table->dateTime('compiled_at');
                $table->uuid('compiled_by_user_id')->nullable();
                $table->string('export_format', 30);
                $table->string('plausibility_status', 20);
                $table->json('plausibility_results')->nullable();
                $table->string('generated_file_path')->nullable();
                $table->string('generated_file_checksum', 80)->nullable();
                $table->dateTime('submitted_at')->nullable();
                $table->string('protocol_receipt_number', 120)->nullable();
                $table->string('receipt_attachment_path')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'obligation_id', 'run_number'], 'stat_run_tenant_obl_number_idx');
            });
        }

        if (! Schema::hasTable('stat_survey_field_values')) {
            Schema::create('stat_survey_field_values', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('declaration_run_id')->constrained('stat_survey_declaration_runs')->cascadeOnDelete();
                $table->string('section_code', 60);
                $table->string('field_code', 80);
                $table->string('field_label_key', 160);
                $table->string('unit', 12)->default('COUNT');
                $table->integer('sort_order')->default(0);
                $table->decimal('computed_raw_value', 18, 4)->default(0);
                $table->decimal('rounded_official_value', 18, 4)->default(0);
                $table->decimal('manual_override_value', 18, 4)->nullable();
                $table->text('override_reason')->nullable();
                $table->uuid('overridden_by')->nullable();
                $table->dateTime('overridden_at')->nullable();
                $table->boolean('is_overridden')->default(false);
                $table->boolean('has_plausibility_flag')->default(false);
                $table->json('drilldown_lineage')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'declaration_run_id', 'section_code'], 'stat_field_tenant_run_section_idx');
                $table->index(['declaration_run_id', 'field_code'], 'stat_field_run_code_idx');
            });
        }

        if (Schema::hasTable('hosp_stays') && ! Schema::hasColumn('hosp_stays', 'guest_country')) {
            Schema::table('hosp_stays', function (Blueprint $table): void {
                $table->string('guest_country', 2)->nullable();
            });
        }
    }

    public function down(): void
    {
        if (Schema::hasTable('hosp_stays') && Schema::hasColumn('hosp_stays', 'guest_country')) {
            Schema::table('hosp_stays', function (Blueprint $table): void {
                $table->dropColumn('guest_country');
            });
        }

        foreach (['stat_survey_field_values', 'stat_survey_declaration_runs', 'stat_account_mapping_rules', 'stat_survey_obligations'] as $tableName) {
            Schema::dropIfExists($tableName);
        }
    }
};
