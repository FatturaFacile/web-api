<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 043 (Issue #339): dual CH/IT supplier master data, ESG onboarding, certification alerts, vendor rating snapshots,
 * purchase order block settings and audited overrides. Built on top of `suppliers` and `supplier_documents`.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('suppliers', function (Blueprint $table): void {
            $table->decimal('rating_score', 5, 2)->nullable();
        });

        Schema::table('supplier_documents', function (Blueprint $table): void {
            $table->string('country_code', 2)->nullable();
            $table->string('certificate_number', 100)->nullable();
            $table->string('issuing_authority', 150)->nullable();
            $table->boolean('is_blocking')->default(false);
            $table->string('verification_status', 20)->default('pending')->index();
            $table->uuid('verified_by')->nullable();
            $table->timestampTz('verified_at')->nullable();
        });

        Schema::create('supplier_master_profiles', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->string('country_code', 2)->index();
            $table->string('legal_name', 255);
            $table->string('trade_name', 255)->nullable();
            $table->string('supplier_type', 40)->default('goods')->index();
            $table->string('default_payment_method', 40)->nullable();
            $table->decimal('minimum_order_value', 15, 2)->nullable();
            $table->unsignedSmallInteger('lead_time_days')->nullable();
            $table->uuid('framework_contract_id')->nullable();
            $table->uuid('price_list_id')->nullable();
            // Switzerland
            $table->string('uid_number', 20)->nullable()->index();
            $table->string('uid_vat_suffix', 4)->nullable();
            $table->boolean('ch_vat_liable')->default(false);
            $table->decimal('ch_vat_rate', 5, 2)->nullable();
            $table->string('avs_status', 30)->nullable();
            $table->string('suva_number', 40)->nullable();
            $table->string('suva_status', 30)->nullable();
            $table->string('legal_form', 40)->nullable();
            $table->string('legal_seat', 150)->nullable();
            $table->string('iban', 34)->nullable();
            $table->boolean('is_qr_iban')->default(false);
            $table->string('qr_reference_type', 4)->nullable();
            $table->string('bic', 11)->nullable();
            $table->string('clearing_number', 10)->nullable();
            // Italy
            $table->string('partita_iva', 16)->nullable()->index();
            $table->string('codice_fiscale', 16)->nullable()->index();
            $table->string('sdi_code', 7)->nullable();
            $table->string('pec_email', 255)->nullable();
            $table->string('regime_fiscale', 4)->nullable();
            $table->boolean('split_payment')->default(false);
            $table->boolean('withholding_enabled')->default(false);
            $table->decimal('withholding_rate', 5, 2)->nullable();
            $table->decimal('withholding_taxable_base_percent', 5, 2)->nullable();
            $table->string('withholding_reason_code', 4)->nullable();
            $table->boolean('pension_fund_enabled')->default(false);
            $table->string('pension_fund_type', 4)->nullable();
            $table->decimal('pension_fund_rate', 5, 2)->nullable();
            $table->boolean('virtual_stamp_duty')->default(false);
            // Lookups
            $table->timestampTz('zefix_verified_at')->nullable();
            $table->timestampTz('vies_verified_at')->nullable();
            $table->json('lookup_payload')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->unique(['tenant_id', 'supplier_id'], 'uq_smp_supplier');
        });

        Schema::create('supplier_master_addresses', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->string('address_type', 30); // headquarters, operational, logistics, billing
            $table->string('street', 255);
            $table->string('postal_code', 20);
            $table->string('city', 120);
            $table->string('province', 60)->nullable();
            $table->string('country_code', 2);
            $table->boolean('is_primary')->default(false);
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->index(['tenant_id', 'supplier_id'], 'idx_sma_supplier');
        });

        Schema::create('supplier_master_contacts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->string('contact_type', 30); // commercial, administrative, accounting, logistics, quality
            $table->string('name', 255);
            $table->string('email', 255)->nullable();
            $table->string('phone', 50)->nullable();
            $table->string('job_title', 100)->nullable();
            $table->boolean('is_primary')->default(false);
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->index(['tenant_id', 'supplier_id'], 'idx_smc_supplier');
        });

        Schema::create('supplier_certification_alerts', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_document_id')->constrained('supplier_documents')->cascadeOnDelete();
            $table->unsignedSmallInteger('threshold_days');
            $table->date('expires_at');
            $table->timestampTz('sent_at');
            $table->unsignedSmallInteger('recipients_count')->default(0);
            $table->timestampsTz();

            $table->unique(['supplier_document_id', 'threshold_days', 'expires_at'], 'uq_sca_doc_threshold');
        });

        Schema::create('supplier_esg_questionnaires', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('code', 60);
            $table->unsignedSmallInteger('version')->default(1);
            $table->string('title_key', 150);
            $table->boolean('is_active')->default(true);
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->unique(['tenant_id', 'code', 'version'], 'uq_seq_code_version');
        });

        Schema::create('supplier_esg_questions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->foreignUuid('questionnaire_id')->constrained('supplier_esg_questionnaires')->cascadeOnDelete();
            $table->string('code', 60);
            $table->string('pillar', 1); // E, S, G, C (operational / financial compliance)
            $table->string('question_type', 20); // boolean, single_choice, multiple_choice, numeric, file
            $table->decimal('weight', 6, 2)->default(1);
            $table->boolean('is_required')->default(true);
            $table->boolean('requires_evidence')->default(false);
            $table->json('options')->nullable(); // [{value, score}] for choices
            $table->json('numeric_rules')->nullable(); // {min, max, higher_is_better}
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->string('label_key', 150);
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->unique(['questionnaire_id', 'code'], 'uq_sq_code');
        });

        Schema::create('supplier_onboardings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->foreignUuid('questionnaire_id')->constrained('supplier_esg_questionnaires')->restrictOnDelete();
            $table->string('status', 20)->default('draft')->index(); // draft, in_progress, submitted, approved, rejected
            $table->json('checklist')->nullable();
            $table->json('pillar_scores')->nullable();
            $table->decimal('overall_score', 5, 2)->nullable();
            $table->timestampTz('submitted_at')->nullable();
            $table->uuid('submitted_by')->nullable();
            $table->timestampTz('decided_at')->nullable();
            $table->uuid('decided_by')->nullable();
            $table->text('decision_notes')->nullable();
            $table->json('signoff')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->index(['tenant_id', 'supplier_id'], 'idx_so_supplier');
        });

        Schema::create('supplier_onboarding_answers', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('onboarding_id')->constrained('supplier_onboardings')->cascadeOnDelete();
            $table->foreignUuid('question_id')->constrained('supplier_esg_questions')->cascadeOnDelete();
            $table->json('value')->nullable();
            $table->uuid('evidence_attachment_id')->nullable();
            $table->decimal('score', 5, 2)->nullable();
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->unique(['onboarding_id', 'question_id'], 'uq_soa_question');
        });

        Schema::create('supplier_rating_settings', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->unique();
            $table->unsignedTinyInteger('weight_otif')->default(35);
            $table->unsignedTinyInteger('weight_quality')->default(30);
            $table->unsignedTinyInteger('weight_price')->default(15);
            $table->unsignedTinyInteger('weight_compliance')->default(20);
            $table->decimal('minimum_score', 5, 2)->default(50);
            $table->unsignedTinyInteger('tier_a_threshold')->default(90);
            $table->unsignedTinyInteger('tier_b_threshold')->default(75);
            $table->unsignedTinyInteger('tier_c_threshold')->default(60);
            $table->string('block_mode_create', 8)->default('warn'); // off, warn, block (warn by default: switching to block is a deliberate company decision)
            $table->string('block_mode_approve', 8)->default('warn');
            $table->string('block_mode_issue', 8)->default('warn');
            $table->boolean('block_on_certifications')->default(true);
            $table->boolean('block_on_rating')->default(true);
            $table->boolean('block_on_status')->default(true);
            $table->json('alert_days')->nullable();
            $table->unsignedSmallInteger('otif_tolerance_days')->default(0);
            $table->decimal('otif_tolerance_percent', 5, 2)->default(0);
            $table->unsignedSmallInteger('evaluation_months')->default(12);
            $table->timestampsTz();
            $table->softDeletesTz();
        });

        Schema::create('supplier_rating_snapshots', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->timestampTz('calculated_at');
            $table->string('trigger', 40)->default('manual');
            $table->decimal('score', 5, 2);
            $table->string('tier', 1);
            $table->decimal('otif_score', 5, 2)->nullable();
            $table->decimal('quality_score', 5, 2)->nullable();
            $table->decimal('price_score', 5, 2)->nullable();
            $table->decimal('compliance_score', 5, 2)->nullable();
            $table->json('weights')->nullable();
            $table->json('sample')->nullable();
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->index(['tenant_id', 'supplier_id', 'calculated_at'], 'idx_srs_supplier_date');
        });

        Schema::create('supplier_po_overrides', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->foreignUuid('supplier_id')->constrained('suppliers')->cascadeOnDelete();
            $table->json('actions'); // create, approve, issue
            $table->text('reason');
            $table->date('valid_until')->nullable();
            $table->uuid('granted_by');
            $table->timestampTz('revoked_at')->nullable();
            $table->uuid('revoked_by')->nullable();
            $table->timestampsTz();
            $table->softDeletesTz();

            $table->index(['tenant_id', 'supplier_id'], 'idx_spo_supplier');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('supplier_po_overrides');
        Schema::dropIfExists('supplier_rating_snapshots');
        Schema::dropIfExists('supplier_rating_settings');
        Schema::dropIfExists('supplier_onboarding_answers');
        Schema::dropIfExists('supplier_onboardings');
        Schema::dropIfExists('supplier_esg_questions');
        Schema::dropIfExists('supplier_esg_questionnaires');
        Schema::dropIfExists('supplier_certification_alerts');
        Schema::dropIfExists('supplier_master_contacts');
        Schema::dropIfExists('supplier_master_addresses');
        Schema::dropIfExists('supplier_master_profiles');

        Schema::table('supplier_documents', function (Blueprint $table): void {
            $table->dropColumn(['country_code', 'certificate_number', 'issuing_authority', 'is_blocking', 'verification_status', 'verified_by', 'verified_at']);
        });

        Schema::table('suppliers', function (Blueprint $table): void {
            $table->dropColumn('rating_score');
        });
    }
};
