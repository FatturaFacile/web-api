<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Task #288: electronic F24 workflow (Entratel flow, quietanza, credit register), CBI SEPA Direct Debit (mandates with an
 * immutable event log, pre-notifications, collection batches, SEDA alignment messages and R-transaction returns).
 * Portable between SQLite and PostgreSQL (no engine specific SQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('f24_delegations', function (Blueprint $table): void {
            $table->boolean('has_compliance_visto')->default(false);
            $table->string('export_format', 12)->nullable();
            $table->string('entratel_file_name', 120)->nullable();
            $table->longText('entratel_content')->nullable();
            $table->string('entratel_hash', 64)->nullable();
            $table->timestamp('exported_at')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->string('submission_reference', 60)->nullable();
            $table->timestamp('settled_at')->nullable();
            $table->timestamp('rejected_at')->nullable();
            $table->string('rejection_reason', 500)->nullable();
            $table->date('quietanza_date')->nullable();
            $table->string('quietanza_protocol', 40)->nullable();
            $table->string('quietanza_bank_reference', 60)->nullable();
            $table->string('quietanza_file_name', 160)->nullable();
            $table->string('quietanza_file_path', 255)->nullable();
            $table->uuid('settlement_journal_id')->nullable();
            $table->uuid('compensation_journal_id')->nullable();
            $table->uuid('settled_by')->nullable();
        });

        Schema::table('f24_delegation_lines', function (Blueprint $table): void {
            $table->string('line_kind', 24)->default('tax');
            $table->string('source_type', 40)->nullable();
            $table->uuid('source_id')->nullable();
            $table->string('reference_period_to', 8)->nullable();
            $table->json('imu_flags')->nullable();
            $table->string('description', 255)->nullable();
        });

        Schema::create('f24_tax_credits', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->string('tax_code', 12);
            $table->string('reference_year', 4);
            $table->decimal('available_amount', 18, 2)->default(0);
            $table->decimal('used_amount', 18, 2)->default(0);
            $table->string('origin', 120)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'tax_code', 'reference_year']);
        });

        Schema::create('sdd_mandates', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('customer_id')->index();
            $table->uuid('bank_account_id')->nullable()->index();
            $table->string('mandate_reference', 35);
            $table->string('scheme', 4)->default('CORE');
            $table->string('sequence_mode', 8)->default('RECURRENT');
            $table->boolean('is_final')->default(false);
            $table->string('status', 12)->default('active')->index();
            $table->date('signature_date');
            $table->date('valid_until')->nullable();
            $table->string('debtor_name', 70);
            $table->string('debtor_iban', 34);
            $table->string('debtor_bic', 11)->nullable();
            $table->string('creditor_identifier', 35)->nullable();
            $table->unsignedSmallInteger('notice_days')->default(14);
            $table->unsignedInteger('collections_count')->default(0);
            $table->timestamp('first_submitted_at')->nullable();
            $table->date('last_collection_date')->nullable();
            $table->string('previous_mandate_reference', 35)->nullable();
            $table->string('previous_debtor_iban', 34)->nullable();
            $table->unsignedSmallInteger('amendment_count')->default(0);
            $table->string('seda_status', 12)->default('not_sent');
            $table->string('document_name', 160)->nullable();
            $table->string('document_path', 255)->nullable();
            $table->timestamp('suspended_at')->nullable();
            $table->timestamp('revoked_at')->nullable();
            $table->string('revocation_reason', 255)->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'mandate_reference']);
        });

        Schema::create('sdd_mandate_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('mandate_id')->index();
            $table->string('event', 32)->index();
            $table->json('payload')->nullable();
            $table->uuid('actor_id')->nullable();
            $table->timestamp('occurred_at');
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('mandate_id')->references('id')->on('sdd_mandates')->cascadeOnDelete();
        });

        Schema::create('sdd_collection_batches', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('bank_account_id')->index();
            $table->string('batch_reference', 40);
            $table->string('scheme', 4);
            $table->date('collection_date');
            $table->string('creditor_identifier', 35);
            $table->string('cbi_cuc', 8)->nullable();
            $table->string('status', 20)->default('draft')->index();
            $table->string('currency', 3)->default('EUR');
            $table->unsignedInteger('items_count')->default(0);
            $table->decimal('total_amount', 18, 2)->default(0);
            $table->string('message_id', 35)->nullable();
            $table->longText('xml_content')->nullable();
            $table->string('xml_sha256', 64)->nullable();
            $table->boolean('prenotification_waived')->default(false);
            $table->timestamp('exported_at')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'batch_reference']);
        });

        Schema::create('sdd_prenotifications', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('mandate_id')->index();
            $table->uuid('receivable_item_id')->index();
            $table->string('mandate_reference', 35);
            $table->decimal('amount', 18, 2);
            $table->string('currency', 3)->default('EUR');
            $table->date('collection_date');
            $table->string('channel', 12)->default('email');
            $table->string('recipient', 190)->nullable();
            $table->string('status', 12)->default('sent')->index();
            $table->unsignedSmallInteger('notice_days');
            $table->text('body')->nullable();
            $table->string('error', 255)->nullable();
            $table->timestamp('notified_at');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('mandate_id')->references('id')->on('sdd_mandates')->cascadeOnDelete();
        });

        Schema::create('sdd_collection_items', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('sdd_collection_batch_id')->index();
            $table->uuid('mandate_id')->index();
            $table->uuid('receivable_item_id')->index();
            $table->uuid('prenotification_id')->nullable();
            $table->decimal('amount', 18, 2);
            $table->string('sequence_type', 4);
            $table->string('end_to_end_id', 35);
            $table->string('remittance_info', 140)->nullable();
            $table->string('status', 12)->default('pending')->index();
            $table->string('return_reason_code', 8)->nullable();
            $table->timestamp('returned_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('sdd_collection_batch_id')->references('id')->on('sdd_collection_batches')->cascadeOnDelete();
            $table->unique(['tenant_id', 'end_to_end_id']);
        });

        Schema::create('seda_messages', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('mandate_id')->index();
            $table->string('direction', 8);
            $table->string('message_type', 16);
            $table->string('status', 12)->default('pending')->index();
            $table->string('reference', 35);
            $table->string('response_code', 8)->nullable();
            $table->longText('payload')->nullable();
            $table->timestamp('processed_at')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('mandate_id')->references('id')->on('sdd_mandates')->cascadeOnDelete();
        });

        Schema::create('sdd_return_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('sdd_collection_item_id')->index();
            $table->uuid('mandate_id')->index();
            $table->uuid('receivable_item_id')->index();
            $table->string('reason_code', 8);
            $table->string('reason_description', 255)->nullable();
            $table->decimal('amount', 18, 2);
            $table->decimal('bank_fee', 18, 2)->default(0);
            $table->string('source_file', 160)->nullable();
            $table->string('mandate_action', 12)->nullable();
            $table->uuid('reversal_journal_id')->nullable();
            $table->timestamp('processed_at');
            $table->uuid('processed_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'sdd_collection_item_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sdd_return_events');
        Schema::dropIfExists('seda_messages');
        Schema::dropIfExists('sdd_collection_items');
        Schema::dropIfExists('sdd_prenotifications');
        Schema::dropIfExists('sdd_collection_batches');
        Schema::dropIfExists('sdd_mandate_events');
        Schema::dropIfExists('sdd_mandates');
        Schema::dropIfExists('f24_tax_credits');

        Schema::table('f24_delegation_lines', function (Blueprint $table): void {
            $table->dropColumn(['line_kind', 'source_type', 'source_id', 'reference_period_to', 'imu_flags', 'description']);
        });

        Schema::table('f24_delegations', function (Blueprint $table): void {
            $table->dropColumn([
                'has_compliance_visto', 'export_format', 'entratel_file_name', 'entratel_content', 'entratel_hash', 'exported_at',
                'submitted_at', 'submission_reference', 'settled_at', 'rejected_at', 'rejection_reason', 'quietanza_date',
                'quietanza_protocol', 'quietanza_bank_reference', 'quietanza_file_name', 'quietanza_file_path',
                'settlement_journal_id', 'compensation_journal_id', 'settled_by',
            ]);
        });
    }
};
