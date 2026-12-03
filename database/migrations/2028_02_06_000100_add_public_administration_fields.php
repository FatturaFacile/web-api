<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #285 — Italian public administration invoicing (FatturaPA FPA12), CIG / CUP financial traceability (L. 136/2010) and NSO order references.
 *
 * Adds, on the existing documents: the PA / healthcare profile of the customer (IPA office verification snapshot, NSO endpoint), the header and line CIG / CUP
 * with the CIG exemption reason on invoices and sales orders, the reference block of the FatturaPA tree (DatiOrdineAcquisto / DatiContratto / DatiConvenzione /
 * DatiRicezione) and the link to the NSO order. Nullable or defaulted columns only, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('contacts', function (Blueprint $table): void {
            $table->boolean('is_public_administration')->default(false);
            $table->boolean('is_healthcare_entity')->default(false);
            $table->string('ipa_office_name')->nullable();
            $table->string('ipa_administration_name')->nullable();
            $table->string('ipa_status', 20)->nullable();
            $table->timestamp('ipa_verified_at')->nullable();
            $table->string('nso_endpoint_id', 60)->nullable()->index();
        });

        Schema::table('invoices', function (Blueprint $table): void {
            $table->string('pa_cig', 15)->nullable();
            $table->string('pa_cup', 15)->nullable();
            $table->string('pa_cig_exemption_reason', 40)->nullable();
            $table->string('pa_split_payment_exemption', 40)->nullable();
            $table->string('pa_reference_block', 20)->nullable();
            $table->string('pa_reference_id', 20)->nullable();
            $table->date('pa_reference_date')->nullable();
            $table->uuid('nso_order_id')->nullable()->index();
        });

        Schema::table('invoice_items', function (Blueprint $table): void {
            $table->string('pa_cig', 15)->nullable();
            $table->string('pa_cup', 15)->nullable();
            $table->uuid('nso_order_line_id')->nullable();
        });

        Schema::table('sales_orders', function (Blueprint $table): void {
            $table->string('pa_cig', 15)->nullable();
            $table->string('pa_cup', 15)->nullable();
            $table->string('pa_cig_exemption_reason', 40)->nullable();
            $table->uuid('nso_order_id')->nullable()->index();
        });

        Schema::table('sales_order_items', function (Blueprint $table): void {
            $table->string('pa_cig', 15)->nullable();
            $table->string('pa_cup', 15)->nullable();
            $table->uuid('nso_order_line_id')->nullable();
        });
    }

    public function down(): void
    {
        Schema::table('sales_order_items', function (Blueprint $table): void {
            $table->dropColumn(['pa_cig', 'pa_cup', 'nso_order_line_id']);
        });

        Schema::table('sales_orders', function (Blueprint $table): void {
            $table->dropIndex(['nso_order_id']);
            $table->dropColumn(['pa_cig', 'pa_cup', 'pa_cig_exemption_reason', 'nso_order_id']);
        });

        Schema::table('invoice_items', function (Blueprint $table): void {
            $table->dropColumn(['pa_cig', 'pa_cup', 'nso_order_line_id']);
        });

        Schema::table('invoices', function (Blueprint $table): void {
            $table->dropIndex(['nso_order_id']);
            $table->dropColumn(['pa_cig', 'pa_cup', 'pa_cig_exemption_reason', 'pa_split_payment_exemption', 'pa_reference_block', 'pa_reference_id', 'pa_reference_date', 'nso_order_id']);
        });

        Schema::table('contacts', function (Blueprint $table): void {
            $table->dropIndex(['nso_endpoint_id']);
            $table->dropColumn(['is_public_administration', 'is_healthcare_entity', 'ipa_office_name', 'ipa_administration_name', 'ipa_status', 'ipa_verified_at', 'nso_endpoint_id']);
        });
    }
};
