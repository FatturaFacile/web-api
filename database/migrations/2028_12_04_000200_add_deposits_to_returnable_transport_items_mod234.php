<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 234 gap-fill: the deposit (cauzione, Pfand) charged for a returnable container. The container type carries the deposit per
 * piece; the deposit ledger records the deposit charged at the shipment, refunded at the return and forfeited when the container
 * is declared lost, with the VAT regime of the company (art. 15 DPR 633/72 nature N1 in Italy, art. 18 LIVA in Switzerland).
 */
return new class extends Migration
{
    public function up(): void
    {
        if (Schema::hasTable('rti_container_types') && ! Schema::hasColumn('rti_container_types', 'deposit_amount')) {
            Schema::table('rti_container_types', function (Blueprint $table): void {
                $table->decimal('deposit_amount', 14, 2)->default(0);
            });
        }

        if (Schema::hasTable('rti_deposit_entries')) {
            return;
        }

        Schema::create('rti_deposit_entries', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('entry_number', 40);
            $table->string('entry_type', 12);
            $table->foreignUuid('rti_container_type_id')->constrained('rti_container_types')->restrictOnDelete();
            $table->foreignUuid('movement_id')->nullable()->constrained('rti_custody_movements')->nullOnDelete();
            $table->uuid('settles_entry_id')->nullable();
            $table->string('counterparty_type', 20);
            $table->uuid('counterparty_id');
            $table->decimal('quantity', 14, 3);
            $table->decimal('unit_amount', 14, 4);
            $table->decimal('amount', 14, 2);
            $table->string('currency', 3);
            $table->string('vat_regime', 40)->nullable();
            $table->string('vat_nature', 8)->nullable();
            $table->decimal('vat_rate', 6, 2)->default(0);
            $table->decimal('vat_amount', 14, 2)->default(0);
            $table->date('entry_date');
            $table->uuid('billing_id')->nullable();
            $table->text('notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'counterparty_type', 'counterparty_id', 'rti_container_type_id'], 'rde_balance_idx');
            $table->index(['tenant_id', 'entry_type', 'entry_date'], 'rde_type_date_idx');
            $table->index('settles_entry_id');
            $table->index('movement_id');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('rti_deposit_entries');

        if (Schema::hasColumn('rti_container_types', 'deposit_amount')) {
            Schema::table('rti_container_types', function (Blueprint $table): void {
                $table->dropColumn('deposit_amount');
            });
        }
    }
};
