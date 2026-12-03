<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #552 (Mod 306) — Mail-to-ERP NLP gateway for certified mail: Italian PEC / European REM mailboxes and the Swiss recognized delivery platforms
 * IncaMail and PrivaSphere. Accounts, the preserved envelopes (original .eml, postacert.eml, daticert.xml, .p7s) with their signature verification and
 * NLP analysis, attachments with extracted text, the legal delivery receipts, the peremptory deadlines extracted from the acts and the pre-approved reply
 * templates. Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data such as
 * the system reply templates). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->accounts();
        $this->messages();
        $this->attachments();
        $this->receipts();
        $this->deadlines();
        $this->templates();
    }

    public function down(): void
    {
        foreach (['certified_reply_templates', 'extracted_legal_deadlines', 'certified_receipts', 'certified_message_attachments', 'certified_messages', 'certified_mail_accounts'] as $table) {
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

    private function accounts(): void
    {
        if (Schema::hasTable('certified_mail_accounts')) {
            return;
        }

        Schema::create('certified_mail_accounts', function (Blueprint $table): void {
            $this->base($table);
            $table->string('name', 120);
            $table->string('provider_type', 20);
            $table->string('preset', 30)->default('custom');
            $table->string('jurisdiction', 2);
            $table->string('address', 190);
            $table->string('imap_host', 190)->nullable();
            $table->unsignedSmallInteger('imap_port')->nullable();
            $table->string('imap_encryption', 10)->default('ssl');
            $table->string('smtp_host', 190)->nullable();
            $table->unsignedSmallInteger('smtp_port')->nullable();
            $table->string('smtp_encryption', 10)->default('ssl');
            $table->string('username', 190)->nullable();
            $table->text('password')->nullable();
            $table->string('api_base_url', 255)->nullable();
            $table->text('api_key')->nullable();
            // Organization certificate of the sender / recipient (PEM): kept encrypted, only its subject is shown.
            $table->text('organization_certificate')->nullable();
            $table->string('organization_certificate_subject', 255)->nullable();
            // ZertES, OEl-LP, SchKG and LP compliance flags of the Swiss platforms.
            $table->json('compliance_flags')->nullable();
            $table->unsignedSmallInteger('polling_interval_minutes')->default(15);
            $table->uuid('default_assignee_user_id')->nullable();
            $table->string('default_assignee_role', 40)->nullable();
            $table->boolean('auto_archive')->default(false);
            $table->boolean('is_active')->default(true);
            // Sync cursor: IMAP UIDVALIDITY + last UID, or the API watermark of the Swiss platforms.
            $table->unsignedBigInteger('uid_validity')->nullable();
            $table->unsignedBigInteger('last_uid')->default(0);
            $table->string('api_watermark', 120)->nullable();
            $table->string('connection_status', 10)->default('never');
            $table->timestamp('last_sync_at')->nullable();
            $table->text('last_error')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'address'], 'cmacc_address_uq');
            $table->index(['tenant_id', 'is_active'], 'cmacc_active_idx');
            $table->index(['tenant_id', 'provider_type'], 'cmacc_provider_idx');
        });
    }

    private function messages(): void
    {
        if (Schema::hasTable('certified_messages')) {
            return;
        }

        Schema::create('certified_messages', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('certified_mail_account_id')->constrained('certified_mail_accounts')->cascadeOnDelete();
            $table->string('message_id', 500);
            $table->string('pec_message_id', 500)->nullable();
            $table->string('thread_id', 500)->nullable();
            $table->string('direction', 10);
            $table->string('provider_type', 20);
            $table->text('subject')->nullable();
            $table->string('from_address', 190)->nullable();
            $table->json('to_addresses')->nullable();
            $table->timestamp('sent_at')->nullable();
            $table->timestamp('received_at')->nullable();
            $table->json('headers')->nullable();
            $table->longText('body_text')->nullable();
            $table->unsignedBigInteger('imap_uid')->nullable();

            // Preserved envelope: the stored files and their SHA-256 checksums.
            $table->string('eml_path', 500)->nullable();
            $table->string('eml_sha256', 64)->nullable();
            $table->string('postacert_path', 500)->nullable();
            $table->string('postacert_sha256', 64)->nullable();
            $table->string('daticert_path', 500)->nullable();
            $table->string('daticert_sha256', 64)->nullable();
            $table->json('daticert')->nullable();
            $table->string('signature_path', 500)->nullable();
            $table->string('signature_sha256', 64)->nullable();
            $table->string('signature_status', 20)->default('missing_signature');
            $table->json('signature_details')->nullable();

            // NLP analysis.
            $table->string('language', 2)->nullable();
            $table->string('act_category', 40)->default('ordinary_certified_comm');
            $table->decimal('confidence', 4, 3)->default(0);
            $table->string('issuing_authority', 255)->nullable();
            $table->string('tax_id', 40)->nullable();
            $table->string('case_reference', 120)->nullable();
            $table->decimal('amount', 14, 2)->nullable();
            $table->string('currency', 3)->nullable();
            $table->text('summary')->nullable();
            $table->json('analysis')->nullable();

            // ERP entity matching.
            $table->uuid('customer_id')->nullable();
            $table->uuid('supplier_id')->nullable();
            $table->uuid('employee_id')->nullable();
            $table->uuid('legal_case_id')->nullable();
            $table->uuid('project_id')->nullable();
            $table->string('link_method', 10)->nullable();

            // Workflow.
            $table->string('triage_status', 20)->default('unassigned');
            $table->uuid('assigned_user_id')->nullable();
            $table->string('assigned_role', 40)->nullable();
            $table->timestamp('taken_charge_at')->nullable();
            $table->uuid('acknowledged_by')->nullable();
            $table->timestamp('acknowledged_at')->nullable();
            $table->unsignedTinyInteger('escalation_level')->default(0);
            $table->timestamp('escalated_at')->nullable();
            $table->json('escalated_to_user_ids')->nullable();
            $table->string('urgency_level', 20)->nullable();
            $table->timestamp('next_due_at')->nullable();
            $table->string('receipt_status', 30)->nullable();

            // Digital preservation (Mod 025).
            $table->string('preservation_state', 10)->default('none');
            $table->uuid('preservation_batch_id')->nullable();
            $table->timestamp('preserved_at')->nullable();
            $table->string('preservation_hash', 64)->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'certified_mail_account_id', 'message_id'], 'cmmsg_account_msg_uq');
            $table->index(['tenant_id', 'message_id'], 'cmmsg_msgid_idx');
            $table->index(['tenant_id', 'triage_status'], 'cmmsg_triage_idx');
            $table->index(['tenant_id', 'urgency_level'], 'cmmsg_urgency_idx');
            $table->index(['tenant_id', 'act_category'], 'cmmsg_category_idx');
            $table->index(['tenant_id', 'received_at'], 'cmmsg_received_idx');
            $table->index(['tenant_id', 'next_due_at'], 'cmmsg_due_idx');
            $table->index(['tenant_id', 'preservation_state'], 'cmmsg_preserve_idx');
        });
    }

    private function attachments(): void
    {
        if (Schema::hasTable('certified_message_attachments')) {
            return;
        }

        Schema::create('certified_message_attachments', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('certified_message_id')->constrained('certified_messages')->cascadeOnDelete();
            $table->string('file_name', 255);
            $table->string('mime_type', 120)->nullable();
            $table->unsignedBigInteger('size_bytes')->default(0);
            $table->string('sha256', 64);
            $table->string('storage_path', 500);
            $table->longText('extracted_text')->nullable();
            $table->string('kind', 12)->default('attachment');
            $this->audit($table);

            $table->index(['tenant_id', 'certified_message_id'], 'cmatt_message_idx');
            $table->index(['tenant_id', 'sha256'], 'cmatt_sha_idx');
        });
    }

    private function receipts(): void
    {
        if (Schema::hasTable('certified_receipts')) {
            return;
        }

        Schema::create('certified_receipts', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('certified_message_id')->constrained('certified_messages')->cascadeOnDelete();
            $table->string('receipt_type', 30);
            $table->string('provider_type', 20);
            $table->timestamp('issued_at')->nullable();
            $table->string('identifier', 500)->nullable();
            $table->string('receipt_message_id', 500)->nullable();
            $table->string('error_code', 40)->nullable();
            $table->string('delivery_mode', 20)->nullable();
            $table->string('issuer', 190)->nullable();
            $table->text('proof_token')->nullable();
            $table->json('daticert')->nullable();
            $table->string('raw_path', 500)->nullable();
            $table->string('raw_sha256', 64)->nullable();
            $table->string('signature_status', 20)->default('missing_signature');
            $table->json('signature_details')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'certified_message_id'], 'cmrec_message_idx');
            $table->index(['tenant_id', 'receipt_type'], 'cmrec_type_idx');
            $table->unique(['certified_message_id', 'receipt_type', 'receipt_message_id'], 'cmrec_unique_uq');
        });
    }

    private function deadlines(): void
    {
        if (Schema::hasTable('extracted_legal_deadlines')) {
            return;
        }

        Schema::create('extracted_legal_deadlines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('certified_message_id')->constrained('certified_messages')->cascadeOnDelete();
            $table->text('clause_excerpt');
            $table->string('rule_code', 60);
            $table->unsignedSmallInteger('offset_value')->nullable();
            $table->string('offset_unit', 10)->default('days');
            $table->date('start_date');
            $table->string('calendar_jurisdiction', 2);
            $table->date('raw_due_date')->nullable();
            $table->timestamp('due_at');
            $table->boolean('calendar_adjusted')->default(false);
            $table->boolean('is_immediate')->default(false);
            $table->string('urgency_level', 20);
            $table->string('status', 10)->default('open');
            $table->uuid('task_id')->nullable();
            $table->uuid('acknowledged_by')->nullable();
            $table->timestamp('acknowledged_at')->nullable();
            $table->uuid('resolved_by')->nullable();
            $table->timestamp('resolved_at')->nullable();
            $table->text('resolution_note')->nullable();
            $table->unsignedTinyInteger('escalation_level')->default(0);
            $table->timestamp('escalated_at')->nullable();
            $table->json('escalated_to_user_ids')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'due_at'], 'cmdl_due_idx');
            $table->index(['tenant_id', 'urgency_level'], 'cmdl_urgency_idx');
            $table->index(['tenant_id', 'status'], 'cmdl_status_idx');
            $table->index(['tenant_id', 'certified_message_id'], 'cmdl_message_idx');
        });
    }

    private function templates(): void
    {
        if (Schema::hasTable('certified_reply_templates')) {
            return;
        }

        Schema::create('certified_reply_templates', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 60);
            $table->string('jurisdiction', 2);
            $table->string('locale', 2);
            $table->string('name', 190);
            $table->string('subject_template', 255);
            $table->text('body_template');
            $table->json('applicable_categories')->nullable();
            $table->json('variables')->nullable();
            $table->boolean('is_active')->default(true);
            $table->boolean('is_system')->default(false);
            $this->audit($table);

            $table->unique(['tenant_id', 'code', 'locale'], 'cmtpl_code_uq');
            $table->index(['tenant_id', 'jurisdiction'], 'cmtpl_juris_idx');
        });
    }
};
