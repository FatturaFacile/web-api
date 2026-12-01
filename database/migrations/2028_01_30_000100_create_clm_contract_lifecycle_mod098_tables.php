<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('clm_contract_agreements')) {
            Schema::create('clm_contract_agreements', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->uuid('legal_entity_id')->nullable()->index();
                $table->string('contract_number', 64);
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('counterparty_type', 32);
                $table->uuid('counterparty_id')->nullable()->index();
                $table->string('counterparty_name', 255)->nullable();
                $table->string('category', 40);
                $table->date('effective_date');
                $table->date('initial_end_date')->nullable();
                $table->string('renewal_type', 32)->default('FixedTerm');
                $table->unsignedInteger('renewal_term_months')->nullable();
                $table->unsignedInteger('termination_notice_days')->default(90);
                $table->date('last_valid_cancellation_date')->nullable()->index();
                $table->decimal('total_contract_value', 18, 4)->default(0);
                $table->decimal('consumed_contract_value', 18, 4)->default(0);
                $table->string('currency', 3)->default('CHF');
                $table->string('indexation_rule', 32)->default('None');
                $table->decimal('indexation_percentage', 8, 4)->nullable();
                $table->timestamp('last_indexed_at')->nullable();
                $table->date('next_indexation_date')->nullable()->index();
                $table->string('status', 32)->default('Draft')->index();
                $table->boolean('requires_double_signature_art_1341')->default(false);
                $table->string('governing_law', 24)->default('CH_OR');
                $table->uuid('owner_user_id')->nullable()->index();
                $table->uuid('dms_document_id')->nullable()->index();
                $table->uuid('signature_envelope_id')->nullable()->index();
                $table->timestamp('primary_signed_at')->nullable();
                $table->timestamp('double_signature_art_1341_signed_at')->nullable();
                $table->date('notice_sent_date')->nullable();
                $table->string('notice_method', 40)->nullable();
                $table->string('notice_protocol_reference', 120)->nullable();
                $table->uuid('notice_attachment_id')->nullable();
                $table->boolean('notice_is_late')->default(false);
                $table->unsignedInteger('current_version_number')->default(1);
                $table->json('metadata')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'contract_number'], 'idx_clm_contract_number');
                $table->index(['tenant_id', 'status'], 'idx_clm_contract_status');
                $table->index(['tenant_id', 'last_valid_cancellation_date'], 'idx_clm_cancellation_date');
                $table->index(['tenant_id', 'category'], 'idx_clm_contract_category');
                $table->index(['tenant_id', 'legal_entity_id'], 'idx_clm_contract_legal_entity');
                $table->index(['tenant_id', 'counterparty_type', 'counterparty_id'], 'idx_clm_counterparty');
            });
        }

        if (! Schema::hasTable('clm_clause_templates')) {
            Schema::create('clm_clause_templates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->string('code', 64);
                $table->string('category', 40);
                $table->string('title', 255);
                $table->json('title_translations')->nullable();
                $table->longText('body');
                $table->json('body_translations')->nullable();
                $table->boolean('is_onerous_art_1341')->default(false)->index();
                $table->string('governing_law', 24)->default('CH_OR');
                $table->unsignedInteger('version')->default(1);
                $table->boolean('is_active')->default(true);
                $table->unsignedSmallInteger('sort_order')->default(0);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'code'], 'idx_clm_clause_tpl_code');
                $table->index(['tenant_id', 'category'], 'idx_clm_clause_tpl_category');
            });
        }

        if (! Schema::hasTable('clm_contract_agreement_clauses')) {
            Schema::create('clm_contract_agreement_clauses', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->uuid('clause_template_id')->nullable()->index();
                $table->string('clause_code', 64);
                $table->string('category', 40);
                $table->string('title', 255);
                $table->longText('body');
                $table->boolean('is_onerous_art_1341')->default(false);
                $table->boolean('is_custom_override')->default(false);
                $table->unsignedInteger('clause_version')->default(1);
                $table->unsignedSmallInteger('sort_order')->default(0);
                $table->timestamp('art_1341_acknowledged_at')->nullable();
                $table->string('art_1341_acknowledged_by', 255)->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['contract_id', 'sort_order'], 'idx_clm_agreement_clauses_order');
            });
        }

        if (! Schema::hasTable('clm_contract_obligations')) {
            Schema::create('clm_contract_obligations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->string('title', 255);
                $table->text('description')->nullable();
                $table->string('obligation_type', 40);
                $table->uuid('owner_user_id')->nullable()->index();
                $table->date('due_date')->index();
                $table->string('recurrence_rule', 255)->nullable();
                $table->string('status', 24)->default('Pending')->index();
                $table->timestamp('completed_at')->nullable();
                $table->uuid('completed_by_user_id')->nullable();
                $table->uuid('evidence_document_id')->nullable();
                $table->timestamp('overdue_notified_at')->nullable();
                $table->text('completion_notes')->nullable();
                $table->uuid('parent_obligation_id')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'status', 'due_date'], 'idx_clm_obligations_status_due');
                $table->index(['tenant_id', 'owner_user_id'], 'idx_clm_obligations_owner');
            });
        }

        if (! Schema::hasTable('clm_contract_versions')) {
            Schema::create('clm_contract_versions', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->unsignedInteger('version_number');
                $table->string('change_summary', 500);
                $table->json('diff_payload')->nullable();
                $table->json('snapshot_payload')->nullable();
                $table->uuid('document_file_id')->nullable();
                $table->string('content_hash', 64);
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['contract_id', 'version_number'], 'uq_clm_contract_version');
            });
        }

        if (! Schema::hasTable('clm_contract_linked_records')) {
            Schema::create('clm_contract_linked_records', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->string('module_code', 32);
                $table->string('linked_entity_type', 120);
                $table->uuid('linked_entity_id')->index();
                $table->string('external_reference', 120)->nullable();
                $table->decimal('committed_amount', 18, 4)->default(0);
                $table->decimal('consumed_amount', 18, 4)->default(0);
                $table->string('currency', 3)->default('CHF');
                $table->boolean('sync_indexation')->default(true);
                $table->timestamp('last_synced_at')->nullable();
                $table->json('metadata')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'contract_id', 'module_code', 'linked_entity_id'], 'uq_clm_linked_record');
            });
        }

        if (! Schema::hasTable('clm_contract_escalations')) {
            Schema::create('clm_contract_escalations', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->unsignedSmallInteger('threshold_days');
                $table->date('target_cancellation_date');
                $table->timestamp('notified_at');
                $table->json('notified_user_ids')->nullable();
                $table->string('channel', 40)->default('mod_008_platform');
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'contract_id', 'threshold_days', 'target_cancellation_date'], 'uq_clm_escalation_once');
            });
        }

        if (! Schema::hasTable('clm_contract_signatures')) {
            Schema::create('clm_contract_signatures', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->nullable()->index();
                $table->foreignUuid('contract_id')->constrained('clm_contract_agreements')->cascadeOnDelete();
                $table->uuid('contract_version_id')->nullable();
                $table->uuid('envelope_id')->nullable()->index();
                $table->string('governing_law', 24);
                $table->string('jurisdiction', 20);
                $table->boolean('requires_double_signature_art_1341')->default(false);
                $table->json('onerous_clause_ids')->nullable();
                $table->json('onerous_clause_summary')->nullable();
                $table->string('status', 32)->default('PendingSignature');
                $table->string('signer_name', 255);
                $table->string('signer_email', 255);
                $table->timestamp('primary_signature_signed_at')->nullable();
                $table->string('primary_signature_hash', 64)->nullable();
                $table->timestamp('double_signature_signed_at')->nullable();
                $table->string('double_signature_hash', 64)->nullable();
                $table->text('double_signature_acknowledgment_text')->nullable();
                $table->timestamp('sent_at')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->uuid('created_by')->nullable();
                $table->uuid('updated_by')->nullable();
                $table->uuid('deleted_by')->nullable();
                $table->timestamps();
                $table->softDeletes();
            });
        }
    }

    public function down(): void
    {
        foreach ([
            'clm_contract_signatures',
            'clm_contract_escalations',
            'clm_contract_linked_records',
            'clm_contract_versions',
            'clm_contract_obligations',
            'clm_contract_agreement_clauses',
            'clm_clause_templates',
            'clm_contract_agreements',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }
};
