<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * ESG and carbon cockpit (Mod 100): regulatory standard, legal entity and sign-off workflow on the reporting period,
     * Scope 2 dual reporting and an audit trail on the activity records, the official source database on the emission
     * factors, auditable social and governance snapshots and the archive of generated disclosure reports. Existing
     * tables are only extended with nullable or defaulted columns.
     */
    public function up(): void
    {
        $this->extendReportingPeriods();
        $this->extendEmissionFactors();
        $this->extendActivityRecords();
        $this->createSocialGovernanceSnapshots();
        $this->createDisclosureReports();
    }

    public function down(): void
    {
        Schema::dropIfExists('esg_disclosure_reports');
        Schema::dropIfExists('esg_social_governance_snapshots');
    }

    private function extendReportingPeriods(): void
    {
        Schema::table('esg_reporting_periods', function (Blueprint $table): void {
            if (! Schema::hasColumn('esg_reporting_periods', 'legal_entity_id')) {
                $table->uuid('legal_entity_id')->nullable();
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'year')) {
                $table->unsignedSmallInteger('year')->nullable();
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'standard')) {
                $table->string('standard', 30)->default('EFRAG_VSME');
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'verified_by')) {
                $table->uuid('verified_by')->nullable();
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'verified_at')) {
                $table->timestamp('verified_at')->nullable();
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'published_at')) {
                $table->timestamp('published_at')->nullable();
            }
            if (! Schema::hasColumn('esg_reporting_periods', 'notes')) {
                $table->text('notes')->nullable();
            }
        });
    }

    private function extendEmissionFactors(): void
    {
        Schema::table('esg_emission_factors', function (Blueprint $table): void {
            if (! Schema::hasColumn('esg_emission_factors', 'source_database')) {
                $table->string('source_database', 30)->nullable();
            }
            if (! Schema::hasColumn('esg_emission_factors', 'market_based_kg_co2e_per_unit')) {
                $table->decimal('market_based_kg_co2e_per_unit', 18, 8)->nullable();
            }
            if (! Schema::hasColumn('esg_emission_factors', 'source_reference_url')) {
                $table->string('source_reference_url', 255)->nullable();
            }
        });
    }

    private function extendActivityRecords(): void
    {
        Schema::table('esg_activity_records', function (Blueprint $table): void {
            if (! Schema::hasColumn('esg_activity_records', 'reporting_period_id')) {
                $table->uuid('reporting_period_id')->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'calculation_method')) {
                $table->string('calculation_method', 20)->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'origin')) {
                $table->string('origin', 20)->default('manual');
            }
            if (! Schema::hasColumn('esg_activity_records', 'source_document_number')) {
                $table->string('source_document_number', 120)->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'source_document_date')) {
                $table->date('source_document_date')->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'market_based_co2e_kg')) {
                $table->decimal('market_based_co2e_kg', 22, 4)->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'is_verified')) {
                $table->boolean('is_verified')->default(false);
            }
            if (! Schema::hasColumn('esg_activity_records', 'verified_by')) {
                $table->uuid('verified_by')->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'verified_at')) {
                $table->timestamp('verified_at')->nullable();
            }
            if (! Schema::hasColumn('esg_activity_records', 'audit_trail_metadata')) {
                $table->json('audit_trail_metadata')->nullable();
            }
        });

        Schema::table('esg_activity_records', function (Blueprint $table): void {
            $table->index(['tenant_id', 'reporting_period_id', 'origin'], 'esg_activity_period_origin_idx');
        });
    }

    private function createSocialGovernanceSnapshots(): void
    {
        if (Schema::hasTable('esg_social_governance_snapshots')) {
            return;
        }

        Schema::create('esg_social_governance_snapshots', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('reporting_period_id');
            $table->date('snapshot_date');
            $table->unsignedInteger('headcount')->default(0);
            $table->decimal('fte', 12, 2)->default(0);
            $table->unsignedInteger('female_count')->default(0);
            $table->unsignedInteger('male_count')->default(0);
            $table->unsignedInteger('other_gender_count')->default(0);
            $table->decimal('gender_pay_gap_unadjusted_percent', 7, 2)->nullable();
            $table->decimal('gender_pay_gap_adjusted_percent', 7, 2)->nullable();
            $table->decimal('turnover_rate_percent', 7, 2)->nullable();
            $table->decimal('training_hours_per_employee', 9, 2)->nullable();
            $table->unsignedInteger('recordable_injuries')->default(0);
            $table->decimal('hours_worked', 14, 2)->default(0);
            $table->unsignedInteger('lost_days')->default(0);
            $table->decimal('ltifr', 9, 3)->nullable();
            $table->decimal('severity_rate', 9, 3)->nullable();
            $table->decimal('model_231_compliance_score', 6, 2)->nullable();
            $table->string('whistleblowing_audit_status', 30)->default('not_available');
            $table->decimal('board_female_percent', 6, 2)->nullable();
            $table->json('source_summary')->nullable();
            $table->boolean('is_manual_override')->default(false);
            $table->text('override_reason')->nullable();
            $table->uuid('synced_by')->nullable();
            $table->timestamp('verified_at')->nullable();
            $table->uuid('verified_by')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'reporting_period_id', 'snapshot_date'], 'esg_sg_snapshots_period_idx');
        });
    }

    private function createDisclosureReports(): void
    {
        if (Schema::hasTable('esg_disclosure_reports')) {
            return;
        }

        Schema::create('esg_disclosure_reports', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('reporting_period_id');
            $table->string('standard', 30);
            $table->string('format', 20);
            $table->string('locale', 5)->default('en');
            $table->string('disk', 30);
            $table->string('file_path', 255);
            $table->string('file_name', 190);
            $table->unsignedBigInteger('size_bytes')->default(0);
            $table->string('checksum_sha256', 64);
            $table->uuid('generated_by')->nullable();
            $table->timestamp('generated_at');
            $table->json('payload_snapshot')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'reporting_period_id', 'generated_at'], 'esg_reports_period_idx');
        });
    }
};
