<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic 153 (Domain 06, customs) - preferential origin certificates EUR.1, EUR-MED and A.TR: the certificate with its exporter,
 * consignee, issuing authority, validity and status (issued, cancelled, replaced), and its goods lines with the tariff code and the
 * origin criterion. Tenant isolation is enforced by the BelongsToTenant global scope. A certificate is a legal document, so it is
 * never deleted: it is cancelled or replaced. Dialect-agnostic: runs identically on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        if (! Schema::hasTable('customs_origin_certificates')) {
            Schema::create('customs_origin_certificates', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
                $table->string('certificate_type', 10);
                $table->string('certificate_number', 40);
                $table->string('status', 15)->default('issued');
                $table->uuid('invoice_id')->nullable()->index();
                $table->uuid('declaration_id')->nullable()->index();
                $table->uuid('free_trade_agreement_id')->nullable();
                $table->string('agreement_code', 40)->nullable();
                $table->string('exporter_name', 200);
                $table->text('exporter_address')->nullable();
                $table->string('exporter_country', 2);
                $table->string('exporter_identifier', 60)->nullable();
                $table->string('consignee_name', 200);
                $table->text('consignee_address')->nullable();
                $table->string('consignee_country', 2);
                $table->string('origin_country', 2);
                $table->string('destination_country', 2);
                $table->text('transport_details')->nullable();
                $table->text('remarks')->nullable();
                $table->string('invoice_number', 60)->nullable();
                $table->date('invoice_date')->nullable();
                $table->string('currency', 3)->nullable();
                $table->string('issuing_authority', 160);
                $table->string('issuing_place', 120)->nullable();
                $table->date('issued_on');
                $table->date('valid_from');
                $table->date('valid_until');
                $table->json('evaluation')->nullable();
                $table->dateTime('cancelled_at')->nullable();
                $table->text('cancellation_reason')->nullable();
                $table->uuid('replaces_id')->nullable()->index();
                $table->uuid('replaced_by_id')->nullable()->index();
                $table->uuid('created_by')->nullable();
                $table->timestamps();

                $table->unique(['tenant_id', 'certificate_number'], 'customs_origin_cert_number_unique');
                $table->index(['tenant_id', 'status', 'valid_until'], 'customs_origin_cert_status_idx');
                $table->index(['tenant_id', 'invoice_id', 'certificate_type'], 'customs_origin_cert_invoice_idx');
            });
        }

        if (! Schema::hasTable('customs_origin_certificate_lines')) {
            Schema::create('customs_origin_certificate_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('certificate_id')->constrained('customs_origin_certificates')->cascadeOnDelete();
                $table->unsignedSmallInteger('line_number');
                $table->uuid('invoice_item_id')->nullable();
                $table->text('description');
                $table->string('hs_code', 12);
                $table->string('origin_criterion', 2);
                $table->string('origin_criterion_detail', 120)->nullable();
                $table->string('country_of_origin', 2)->nullable();
                $table->decimal('quantity', 14, 4)->default(0);
                $table->string('unit', 10)->nullable();
                $table->decimal('gross_weight_kg', 12, 3)->nullable();
                $table->decimal('value', 14, 2)->default(0);
                $table->timestamps();

                $table->index(['tenant_id', 'certificate_id', 'line_number'], 'customs_origin_cert_line_idx');
            });
        }
    }

    public function down(): void
    {
        Schema::dropIfExists('customs_origin_certificate_lines');
        Schema::dropIfExists('customs_origin_certificates');
    }
};
