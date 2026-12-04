<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Supplier document qualification: criticality, supplier category link, legal reference, issuing authority,
     * per-requirement alert steps and translation keys on the requirements; review notes, file hash, expiry moment and
     * supersession link on the submissions. Columns are added only; existing rows keep their meaning (criticality
     * WARNING, alert steps derived from alert_days). Statuses are validated by the application.
     */
    public function up(): void
    {
        Schema::table('sp_document_requirements', function (Blueprint $table): void {
            $table->string('criticality', 10)->default('WARNING');
            $table->uuid('supplier_category_id')->nullable();
            $table->string('legal_reference', 255)->nullable();
            $table->string('issuing_authority', 150)->nullable();
            $table->json('alert_thresholds')->nullable();
            $table->string('name_key', 150)->nullable();
            $table->string('description_key', 150)->nullable();

            $table->index(['tenant_id', 'criticality'], 'sp_doc_req_criticality_idx');
            $table->index(['tenant_id', 'supplier_category_id'], 'sp_doc_req_category_idx');
        });

        Schema::table('sp_document_submissions', function (Blueprint $table): void {
            $table->timestamp('expired_at')->nullable();
            $table->text('reviewer_notes')->nullable();
            $table->string('file_sha256', 64)->nullable();
            $table->uuid('superseded_by_id')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('sp_document_submissions', function (Blueprint $table): void {
            $table->dropColumn(['expired_at', 'reviewer_notes', 'file_sha256', 'superseded_by_id']);
        });

        Schema::table('sp_document_requirements', function (Blueprint $table): void {
            $table->dropIndex('sp_doc_req_criticality_idx');
            $table->dropIndex('sp_doc_req_category_idx');
            $table->dropColumn(['criticality', 'supplier_category_id', 'legal_reference', 'issuing_authority', 'alert_thresholds', 'name_key', 'description_key']);
        });
    }
};
