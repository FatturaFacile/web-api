<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #432 (Mod 186) — consignment stock, goods on approval and call-off stock: the agreements (with the virtual logical warehouse at the partner), the lot
 * positions tied to the original delivery notes (FIFO, 365-day deadline), the consumption declarations and the register of Art. 50 co. 5-bis DL 331/1993.
 * Tenant isolation is the application level TenantScope. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->agreements();
        $this->lotPositions();
        $this->declarations();
        $this->registerEntries();
    }

    public function down(): void
    {
        foreach (['consignment_stock_register_entries', 'consignment_stock_declarations', 'consignment_stock_lot_positions', 'consignment_stock_agreements'] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function agreements(): void
    {
        if (Schema::hasTable('consignment_stock_agreements')) {
            return;
        }

        Schema::create('consignment_stock_agreements', function (Blueprint $table): void {
            $this->base($table);
            $table->string('agreement_number', 40);
            $table->uuid('partner_id');
            $table->string('direction', 30);
            $table->string('agreement_type', 40);
            $table->string('fiscal_jurisdiction', 10)->default('IT_EU');
            $table->uuid('virtual_logical_warehouse_id')->nullable();
            $table->unsignedSmallInteger('statutory_max_days_limit')->default(365);
            $table->boolean('auto_invoice_on_expiry')->default(true);
            $table->decimal('min_stock_threshold', 14, 4)->nullable();
            $table->decimal('max_stock_threshold', 14, 4)->nullable();
            $table->string('status', 20)->default('active');
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'agreement_number'], 'cs_agreement_number_uq');
            $table->index(['tenant_id', 'direction', 'status'], 'cs_agreement_lookup_idx');
            $table->index(['tenant_id', 'partner_id'], 'cs_agreement_partner_idx');
        });
    }

    private function lotPositions(): void
    {
        if (Schema::hasTable('consignment_stock_lot_positions')) {
            return;
        }

        Schema::create('consignment_stock_lot_positions', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('agreement_id')->constrained('consignment_stock_agreements')->cascadeOnDelete();
            // The delivery note that sent the goods (outbound) or the delivery note of the supplier that the number and date below quote (inbound).
            $table->uuid('source_delivery_note_ddt_id')->nullable();
            $table->string('source_ddt_number', 60)->nullable();
            $table->date('source_ddt_date')->nullable();
            $table->date('delivery_date');
            $table->date('statutory_1year_deadline_date');
            $table->uuid('product_id');
            $table->string('batch_or_serial_number', 80)->nullable();
            $table->decimal('initial_delivered_qty', 14, 4);
            $table->decimal('consumed_invoiced_qty', 14, 4)->default(0);
            $table->decimal('returned_to_main_stock_qty', 14, 4)->default(0);
            $table->decimal('remaining_open_qty_at_partner', 14, 4);
            $table->decimal('agreed_unit_price_at_delivery', 14, 4)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->uuid('vat_rate_id')->nullable();
            $table->decimal('tax_rate', 7, 4)->default(0);
            $table->string('status', 30)->default('open');
            $table->timestamp('notified_30d_at')->nullable();
            $table->timestamp('notified_7d_at')->nullable();
            $table->timestamp('closed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'status', 'statutory_1year_deadline_date'], 'cs_lot_deadline_idx');
            $table->index(['agreement_id', 'product_id', 'delivery_date'], 'cs_lot_fifo_idx');
        });
    }

    private function declarations(): void
    {
        if (Schema::hasTable('consignment_stock_declarations')) {
            return;
        }

        Schema::create('consignment_stock_declarations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('agreement_id')->constrained('consignment_stock_agreements')->cascadeOnDelete();
            $table->string('declaration_type', 40);
            $table->date('period_date');
            $table->uuid('reported_by_user_id')->nullable();
            $table->json('consumed_lines_json');
            $table->uuid('generated_invoice_or_self_invoice_id')->nullable();
            $table->string('generated_document_type', 30)->nullable();
            $table->decimal('total_net', 14, 2)->default(0);
            $table->decimal('total_gross', 14, 2)->default(0);
            $table->string('status', 20)->default('posted');
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'agreement_id', 'period_date'], 'cs_declaration_agreement_idx');
        });
    }

    private function registerEntries(): void
    {
        if (Schema::hasTable('consignment_stock_register_entries')) {
            return;
        }

        Schema::create('consignment_stock_register_entries', function (Blueprint $table): void {
            $this->base($table);
            $table->unsignedBigInteger('entry_number');
            $table->foreignUuid('agreement_id')->constrained('consignment_stock_agreements')->cascadeOnDelete();
            $table->uuid('lot_position_id')->nullable();
            $table->date('entry_date');
            $table->string('movement_type', 20);
            $table->string('direction', 30);
            $table->uuid('partner_id');
            $table->string('partner_vat_number', 40)->nullable();
            $table->string('partner_country', 2)->nullable();
            $table->string('ddt_number', 60)->nullable();
            $table->date('ddt_date')->nullable();
            $table->uuid('product_id');
            $table->string('batch_or_serial_number', 80)->nullable();
            $table->decimal('quantity_loaded', 14, 4)->default(0);
            $table->decimal('quantity_unloaded', 14, 4)->default(0);
            $table->decimal('quantity_returned', 14, 4)->default(0);
            $table->string('invoice_reference', 60)->nullable();
            $table->uuid('invoice_id')->nullable();
            $table->string('intrastat_section', 20)->nullable();
            $table->string('fiscal_note', 40)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'entry_number'], 'cs_register_number_uq');
            $table->index(['tenant_id', 'entry_date'], 'cs_register_date_idx');
            $table->index(['tenant_id', 'agreement_id'], 'cs_register_agreement_idx');
        });
    }
};
