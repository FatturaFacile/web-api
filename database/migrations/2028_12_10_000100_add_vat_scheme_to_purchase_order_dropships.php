<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 046: the VAT scheme (domestic, triangulation, intra-EU, import/export) resolved for a dropshipment, with the
 * reverse charge flags, the invoice annotation keys, the Intrastat flag and the audit of a manual override.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('purchase_order_dropships', function (Blueprint $table): void {
            $table->string('vat_scheme', 30)->nullable()->after('billing_authorization_reference');
            $table->string('vat_scheme_source', 10)->default('auto')->after('vat_scheme'); // auto, manual
            $table->string('vat_buyer_country', 2)->nullable()->after('vat_scheme_source');
            $table->string('vat_supplier_country', 2)->nullable()->after('vat_buyer_country');
            $table->string('vat_customer_country', 2)->nullable()->after('vat_supplier_country');
            $table->boolean('vat_reverse_charge_purchase')->default(false)->after('vat_customer_country');
            $table->boolean('vat_reverse_charge_sale')->default(false)->after('vat_reverse_charge_purchase');
            $table->boolean('vat_import')->default(false)->after('vat_reverse_charge_sale');
            $table->boolean('vat_zero_rated_sale')->default(false)->after('vat_import');
            $table->boolean('vat_requires_foreign_registration')->default(false)->after('vat_zero_rated_sale');
            $table->json('vat_annotation_keys')->nullable()->after('vat_requires_foreign_registration');
            $table->string('vat_legal_reference', 80)->nullable()->after('vat_annotation_keys');
            $table->boolean('intrastat_required')->default(false)->after('vat_legal_reference');
            $table->string('intrastat_flow', 10)->nullable()->after('intrastat_required'); // arrivals, dispatches
            $table->text('vat_override_reason')->nullable()->after('intrastat_flow');
            $table->uuid('vat_overridden_by')->nullable()->after('vat_override_reason');
            $table->timestamp('vat_overridden_at')->nullable()->after('vat_overridden_by');
        });
    }

    public function down(): void
    {
        Schema::table('purchase_order_dropships', function (Blueprint $table): void {
            $table->dropColumn([
                'vat_scheme', 'vat_scheme_source', 'vat_buyer_country', 'vat_supplier_country', 'vat_customer_country',
                'vat_reverse_charge_purchase', 'vat_reverse_charge_sale', 'vat_import', 'vat_zero_rated_sale',
                'vat_requires_foreign_registration', 'vat_annotation_keys', 'vat_legal_reference', 'intrastat_required',
                'intrastat_flow', 'vat_override_reason', 'vat_overridden_by', 'vat_overridden_at',
            ]);
        });
    }
};
