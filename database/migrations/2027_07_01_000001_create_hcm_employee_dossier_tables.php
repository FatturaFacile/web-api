<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('hr_employees')) {
            Schema::table('hr_employees', function (Blueprint $table): void {
                if (! Schema::hasColumn('hr_employees', 'legal_entity_id')) {
                    $table->uuid('legal_entity_id')->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'tax_residency_country')) {
                    $table->string('tax_residency_country', 2)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'domicile_address')) {
                    $table->string('domicile_address')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'domicile_postal_code')) {
                    $table->string('domicile_postal_code', 20)->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'domicile_city')) {
                    $table->string('domicile_city', 120)->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'domicile_municipality_code')) {
                    $table->string('domicile_municipality_code', 20)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'is_within_20km_border_zone')) {
                    $table->boolean('is_within_20km_border_zone')->default(false)->index();
                }
                if (! Schema::hasColumn('hr_employees', 'marital_status')) {
                    $table->string('marital_status', 32)->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'dependent_children_count')) {
                    $table->unsignedInteger('dependent_children_count')->default(0);
                }
                if (! Schema::hasColumn('hr_employees', 'swiss_ahv_number')) {
                    $table->text('swiss_ahv_number')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'swiss_ahv_hash')) {
                    $table->string('swiss_ahv_hash', 64)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'italian_codice_fiscale')) {
                    $table->text('italian_codice_fiscale')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'italian_cf_hash')) {
                    $table->string('italian_cf_hash', 64)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'iban')) {
                    $table->text('iban')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'iban_hash')) {
                    $table->string('iban_hash', 64)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employees', 'bic_swift')) {
                    $table->string('bic_swift', 20)->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'bank_name')) {
                    $table->string('bank_name', 120)->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'medical_fitness_notes')) {
                    $table->text('medical_fitness_notes')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'disciplinary_notes')) {
                    $table->text('disciplinary_notes')->nullable();
                }
                if (! Schema::hasColumn('hr_employees', 'emergency_contact_encrypted')) {
                    $table->text('emergency_contact_encrypted')->nullable();
                }
            });
        }

        if (Schema::hasTable('hr_employment_contracts')) {
            Schema::table('hr_employment_contracts', function (Blueprint $table): void {
                if (! Schema::hasColumn('hr_employment_contracts', 'contract_number')) {
                    $table->string('contract_number', 64)->nullable()->index();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'instalments_count')) {
                    $table->unsignedTinyInteger('instalments_count')->default(13);
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'monthly_gross_salary')) {
                    $table->text('monthly_gross_salary')->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'currency')) {
                    $table->string('currency', 3)->default('CHF');
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'work_location')) {
                    $table->string('work_location', 160)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'termination_date')) {
                    $table->date('termination_date')->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'termination_reason')) {
                    $table->string('termination_reason', 255)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'ch_withholding_tax_applicable')) {
                    $table->boolean('ch_withholding_tax_applicable')->default(false);
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'ch_quellensteuer_tariff_code')) {
                    $table->string('ch_quellensteuer_tariff_code', 16)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'ch_bvg_lpp_plan')) {
                    $table->string('ch_bvg_lpp_plan', 120)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'ch_uvg_laa_category')) {
                    $table->string('ch_uvg_laa_category', 64)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'ch_ktg_ijm_rate')) {
                    $table->decimal('ch_ktg_ijm_rate', 6, 4)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_ccnl_name')) {
                    $table->string('it_ccnl_name', 120)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_ccnl_level')) {
                    $table->string('it_ccnl_level', 64)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_tfr_destination')) {
                    $table->string('it_tfr_destination', 64)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_inps_matricola')) {
                    $table->string('it_inps_matricola', 64)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_inail_pat_code')) {
                    $table->string('it_inail_pat_code', 64)->nullable();
                }
                if (! Schema::hasColumn('hr_employment_contracts', 'it_irpef_municipal_surcharge_rate')) {
                    $table->decimal('it_irpef_municipal_surcharge_rate', 6, 4)->nullable();
                }
            });
        }

        Schema::create('border_municipalities', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->string('istat_code', 16)->unique();
            $table->string('municipality_name', 160)->index();
            $table->string('province_code', 4)->index();
            $table->string('canton_code', 4)->index();
            $table->boolean('is_within_20km')->default(true)->index();
            $table->string('agreement_list_version', 32)->default('2024');
            $table->timestamps();
        });

        Schema::create('employee_dossier_history', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('employee_id')->index();
            $table->uuid('contract_id')->nullable()->index();
            $table->string('change_type', 48)->index();
            $table->date('effective_date')->index();
            $table->timestamp('recorded_at')->index();
            $table->uuid('recorded_by_user_id')->nullable()->index();
            $table->text('previous_snapshot_encrypted')->nullable();
            $table->text('new_snapshot_encrypted')->nullable();
            $table->string('reason', 500)->nullable();
            $table->timestamps();
        });

        Schema::create('swiss_work_permit_profiles', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('employee_id')->unique();
            $table->string('permit_type', 48)->index();
            $table->text('permit_number')->nullable();
            $table->string('issuing_canton', 4)->nullable()->index();
            $table->date('issue_date')->nullable();
            $table->date('permit_expiry_date')->nullable()->index();
            $table->date('renewal_submitted_at')->nullable();
            $table->string('cross_border_regime', 48)->default('NotApplicable')->index();
            $table->date('first_cross_border_employment_date')->nullable();
            $table->boolean('weekly_return_confirmed')->default(false);
            $table->date('weekly_return_last_verified_at')->nullable();
            $table->decimal('remote_work_days_cap_percent', 5, 2)->default(25.00);
            $table->unsignedInteger('annual_working_days_baseline')->default(220);
            $table->decimal('remote_work_days_used_ytd', 5, 1)->default(0.0);
            $table->timestamps();
        });

        Schema::create('employee_remote_work_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('employee_id')->index();
            $table->date('work_date')->index();
            $table->decimal('day_fraction', 3, 1)->default(1.0);
            $table->string('source', 32)->default('manual');
            $table->string('notes', 500)->nullable();
            $table->timestamps();
        });

        Schema::create('payslip_split_batches', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('legal_entity_id')->nullable()->index();
            $table->uuid('uploaded_by_user_id')->nullable()->index();
            $table->string('original_filename', 255);
            $table->string('storage_disk', 64)->default('local');
            $table->string('document_type', 48)->index();
            $table->unsignedSmallInteger('period_year')->index();
            $table->unsignedTinyInteger('period_month')->nullable()->index();
            $table->unsignedInteger('total_pages')->default(0);
            $table->unsignedInteger('matched_pages')->default(0);
            $table->unsignedInteger('unmatched_pages')->default(0);
            $table->string('status', 48)->default('processing')->index();
            $table->json('unmatched_pages_report')->nullable();
            $table->timestamps();
        });

        Schema::create('employee_document_deliveries', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('employee_id')->index();
            $table->uuid('batch_id')->nullable()->index();
            $table->string('document_type', 48)->index();
            $table->unsignedSmallInteger('period_year')->index();
            $table->unsignedTinyInteger('period_month')->nullable()->index();
            $table->string('file_path', 500);
            $table->string('file_hash_sha256', 64);
            $table->unsignedBigInteger('file_size_bytes')->default(0);
            $table->string('matched_identifier_type', 32)->default('manual');
            $table->timestamp('published_at')->nullable()->index();
            $table->timestamp('viewed_at')->nullable();
            $table->string('viewed_ip', 45)->nullable();
            $table->string('viewed_user_agent', 500)->nullable();
            $table->timestamp('downloaded_at')->nullable();
            $table->string('downloaded_ip', 45)->nullable();
            $table->string('downloaded_user_agent', 500)->nullable();
            $table->timestamps();
        });

        Schema::create('employee_document_access_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('delivery_id')->index();
            $table->uuid('employee_id')->index();
            $table->uuid('actor_user_id')->nullable()->index();
            $table->string('action', 32)->index();
            $table->string('ip_address', 45)->nullable();
            $table->string('user_agent', 500)->nullable();
            $table->timestamp('occurred_at')->index();
            $table->timestamps();
        });

        Schema::create('employee_profile_change_requests', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('employee_id')->index();
            $table->uuid('requested_by_user_id')->nullable()->index();
            $table->string('field_group', 48)->index();
            $table->text('proposed_payload_encrypted');
            $table->string('status', 32)->default('pending')->index();
            $table->uuid('reviewed_by_user_id')->nullable()->index();
            $table->timestamp('reviewed_at')->nullable();
            $table->string('rejection_reason', 500)->nullable();
            $table->timestamps();
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('employee_profile_change_requests');
        Schema::dropIfExists('employee_document_access_logs');
        Schema::dropIfExists('employee_document_deliveries');
        Schema::dropIfExists('payslip_split_batches');
        Schema::dropIfExists('employee_remote_work_logs');
        Schema::dropIfExists('swiss_work_permit_profiles');
        Schema::dropIfExists('employee_dossier_history');
        Schema::dropIfExists('border_municipalities');
    }
};
