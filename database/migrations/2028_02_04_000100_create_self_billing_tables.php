<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Self-billing (Gutschriftsverfahren / fatturazione per conto del fornitore) of the supplier portal: agreements with
     * the contracted suppliers, billing runs with their lines, the unique link of every billed source (goods receipt line
     * or certified work) and the history. Suppliers, receipts and certifications are referenced by id. Statuses are
     * validated by the application so the schema runs on every database engine.
     */
    public function up(): void
    {
        Schema::create('sp_self_billing_agreements', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('supplier_id');
            $table->string('agreement_number', 40);
            $table->string('status', 24)->default('DRAFT');
            $table->string('fiscal_regime', 2);
            $table->string('document_type', 4)->nullable();
            $table->string('source_type', 12);
            $table->string('frequency', 12)->default('MANUAL');
            $table->date('effective_from');
            $table->date('effective_to')->nullable();
            $table->string('series_prefix', 8);
            $table->unsignedInteger('series_next_number')->default(1);
            $table->unsignedSmallInteger('series_year')->nullable();
            $table->boolean('series_yearly_reset')->default(true);
            $table->unsignedTinyInteger('series_padding')->default(4);
            $table->string('currency', 3)->default('EUR');
            $table->string('document_language', 2)->nullable();
            $table->string('supplier_fiscal_regime', 4)->nullable();
            $table->decimal('default_vat_rate', 5, 2)->nullable();
            $table->string('default_vat_nature', 6)->nullable();
            $table->string('vat_legal_reference', 200)->nullable();
            $table->unsignedSmallInteger('payment_terms_days')->default(30);
            $table->string('payment_terms_code', 30)->nullable();
            $table->date('acceptance_signed_on')->nullable();
            $table->string('acceptance_reference', 100)->nullable();
            $table->string('acceptance_document_path', 255)->nullable();
            $table->string('acceptance_source', 10)->nullable();
            $table->timestamp('accepted_at')->nullable();
            $table->string('accepted_ip', 45)->nullable();
            $table->string('accepted_user_agent', 255)->nullable();
            $table->uuid('accepted_portal_access_id')->nullable();
            $table->string('accepted_by_label', 255)->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('submitted_by')->nullable();
            $table->timestamp('submitted_at')->nullable();
            $table->uuid('decided_by')->nullable();
            $table->timestamp('decided_at')->nullable();
            $table->text('status_reason')->nullable();
            $table->date('last_period_to')->nullable();
            $table->date('next_run_on')->nullable();
            $table->timestamp('last_run_at')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'agreement_number']);
            $table->unique(['tenant_id', 'series_prefix']);
            $table->index(['tenant_id', 'supplier_id', 'status']);
            $table->index(['tenant_id', 'status', 'next_run_on']);
        });

        Schema::create('sp_self_billing_runs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('agreement_id')->constrained('sp_self_billing_agreements')->restrictOnDelete();
            $table->uuid('supplier_id');
            $table->string('status', 12)->default('DRAFT');
            $table->string('trigger', 10)->default('MANUAL');
            $table->string('fiscal_regime', 2);
            $table->string('document_type', 4)->nullable();
            $table->string('source_type', 12);
            $table->date('period_from');
            $table->date('period_to');
            $table->string('currency', 3);
            $table->string('document_language', 2)->nullable();
            $table->string('document_number', 30)->nullable();
            $table->date('document_date')->nullable();
            $table->unsignedSmallInteger('sequence_year')->nullable();
            $table->unsignedInteger('sequence_number')->nullable();
            $table->unsignedInteger('line_count')->default(0);
            $table->decimal('total_net', 15, 2)->default(0);
            $table->decimal('total_tax', 15, 2)->default(0);
            $table->decimal('total_gross', 15, 2)->default(0);
            $table->json('vat_breakdown')->nullable();
            $table->json('structured_document')->nullable();
            $table->string('payment_reference', 40)->nullable();
            $table->date('payment_due_date')->nullable();
            $table->string('storage_disk', 40)->nullable();
            $table->string('xml_path', 255)->nullable();
            $table->string('pdf_path', 255)->nullable();
            $table->string('json_path', 255)->nullable();
            $table->string('xml_sha256', 64)->nullable();
            $table->string('pdf_sha256', 64)->nullable();
            $table->unsignedSmallInteger('generation_count')->default(0);
            $table->string('sdi_file_name', 60)->nullable();
            $table->string('sdi_progressive', 10)->nullable();
            $table->string('sdi_identifier', 100)->nullable();
            $table->string('sdi_status', 12)->nullable();
            $table->timestamp('sdi_sent_at')->nullable();
            $table->timestamp('sdi_outcome_at')->nullable();
            $table->text('sdi_error')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamp('generated_at')->nullable();
            $table->uuid('generated_by')->nullable();
            $table->timestamp('issued_at')->nullable();
            $table->uuid('issued_by')->nullable();
            $table->timestamp('cancelled_at')->nullable();
            $table->uuid('cancelled_by')->nullable();
            $table->text('cancel_reason')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'agreement_id', 'document_number']);
            $table->index(['tenant_id', 'supplier_id', 'status']);
            $table->index(['tenant_id', 'status', 'created_at']);
        });

        Schema::create('sp_self_billing_run_lines', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('run_id')->constrained('sp_self_billing_runs')->cascadeOnDelete();
            $table->unsignedInteger('line_number');
            $table->string('source_kind', 20);
            $table->uuid('source_id');
            $table->uuid('source_header_id')->nullable();
            $table->string('source_reference', 100)->nullable();
            $table->string('description', 500);
            $table->decimal('quantity', 15, 4)->default(1);
            $table->string('uom', 20)->nullable();
            $table->decimal('unit_price', 15, 4)->default(0);
            $table->decimal('net_amount', 15, 2)->default(0);
            $table->decimal('vat_rate', 5, 2)->default(0);
            $table->string('vat_nature', 6)->nullable();
            $table->date('performance_date')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'run_id']);
        });

        Schema::create('sp_self_billing_source_links', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('run_id')->constrained('sp_self_billing_runs')->cascadeOnDelete();
            $table->string('source_kind', 20);
            $table->uuid('source_id');
            $table->timestamps();
            $table->softDeletes();

            // One billing per source, whatever the run: the guard against double billing.
            $table->unique(['tenant_id', 'source_kind', 'source_id'], 'sp_sb_source_once');
            $table->index(['tenant_id', 'run_id']);
        });

        Schema::create('sp_self_billing_events', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('subject_type', 12);
            $table->uuid('subject_id');
            $table->string('event', 40);
            $table->string('from_status', 24)->nullable();
            $table->string('to_status', 24)->nullable();
            $table->uuid('actor_id')->nullable();
            $table->string('actor_type', 12)->default('USER');
            $table->string('ip', 45)->nullable();
            $table->json('payload')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'subject_type', 'subject_id']);
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('sp_self_billing_events');
        Schema::dropIfExists('sp_self_billing_source_links');
        Schema::dropIfExists('sp_self_billing_run_lines');
        Schema::dropIfExists('sp_self_billing_runs');
        Schema::dropIfExists('sp_self_billing_agreements');
    }
};
