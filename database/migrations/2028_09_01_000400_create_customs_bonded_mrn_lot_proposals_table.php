<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * MRN lot proposals of the bonded warehouses: one row per item of an accepted customs import declaration, waiting for the
 * warehouse keeper to confirm (or reject) the entry into a warehouse authorization. Dialect-agnostic. No foreign key to the
 * customs tables: the modules are linked by an event, not by the schema.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('customs_bonded_mrn_lot_proposals', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->index()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('customs_declaration_id')->index();
            $table->uuid('customs_declaration_item_id')->unique();
            $table->string('trigger', 30);
            $table->string('mrn', 21);
            $table->unsignedInteger('mrn_item_number');
            $table->uuid('product_id')->nullable();
            $table->string('taric_hs_code', 10);
            $table->string('country_of_origin', 2)->nullable();
            $table->boolean('preferential_origin')->default(false);
            $table->decimal('suggested_quantity', 15, 4)->nullable();
            $table->decimal('net_weight_kg', 15, 3)->default(0);
            $table->decimal('gross_weight_kg', 15, 3)->default(0);
            $table->decimal('customs_statistical_value', 15, 2)->default(0);
            $table->decimal('duty_rate_percent', 9, 4)->nullable();
            $table->date('entry_date');
            $table->uuid('suggested_authorization_id')->nullable();
            $table->string('status', 15)->default('pending');
            $table->uuid('bonded_mrn_lot_id')->nullable();
            $table->string('failure_reason', 500)->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status'], 'idx_bonded_proposal_tenant_status');
            $table->index(['tenant_id', 'mrn'], 'idx_bonded_proposal_tenant_mrn');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('customs_bonded_mrn_lot_proposals');
    }
};
