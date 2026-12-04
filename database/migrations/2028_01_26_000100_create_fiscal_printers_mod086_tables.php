<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Fiscal printers and CH/IT receipt compliance (Mod 086, issue 347): fiscal devices (Italian Registratore Telematico,
 * AdE cloud commercial document, Swiss ESC/POS) with their payment terminal, the fiscal receipts emitted through them
 * (sale, void, return), the daily Z closures that feed the corrispettivi register and the ledger, and the EFT/POS
 * transactions. States are plain strings validated by the application and JSON columns are text, so the migration
 * runs unchanged on SQLite and PostgreSQL.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::create('fiscal_printer_devices', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('store_warehouse_id')->nullable()->constrained('warehouses')->nullOnDelete();
            $table->foreignUuid('pos_terminal_id')->nullable()->constrained('pos_terminals')->nullOnDelete();
            $table->string('name', 120);
            $table->string('country_code', 2);
            $table->string('driver_protocol', 40);
            $table->string('matricola_rt', 20)->nullable();
            $table->string('ip_address_or_serial_port', 120)->nullable();
            $table->unsignedInteger('port')->nullable();
            $table->unsignedInteger('timeout_ms')->default(5000);
            $table->string('uid_mwst', 30)->nullable();
            $table->text('vat_department_mapping_json')->nullable();
            $table->text('payment_terminal_config_json')->nullable();
            $table->text('driver_config_encrypted')->nullable();
            $table->string('status', 30)->default('Offline');
            $table->timestamp('last_ping_at')->nullable();
            $table->timestamp('last_z_closure_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'country_code', 'status'], 'fpd_tenant_country_status');
            $table->index(['tenant_id', 'store_warehouse_id'], 'fpd_tenant_store');
            $table->index(['tenant_id', 'pos_terminal_id'], 'fpd_tenant_terminal');
        });

        Schema::create('fiscal_receipt_emissions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('pos_order_id')->nullable()->constrained('pos_sales')->nullOnDelete();
            $table->foreignUuid('fiscal_device_id')->constrained('fiscal_printer_devices')->cascadeOnDelete();
            $table->string('document_type', 20);
            $table->unsignedInteger('z_closure_number')->nullable();
            $table->unsignedInteger('receipt_progressive_number')->nullable();
            $table->string('lottery_code', 8)->nullable();
            $table->string('customer_tax_id_for_invoice', 20)->nullable();
            $table->uuid('original_emission_id')->nullable();
            $table->string('original_matricola_rt', 20)->nullable();
            $table->date('original_emission_date')->nullable();
            $table->unsignedInteger('original_z_closure_number')->nullable();
            $table->unsignedInteger('original_receipt_number')->nullable();
            $table->decimal('cash_amount', 15, 2)->default(0);
            $table->decimal('electronic_amount', 15, 2)->default(0);
            $table->decimal('cash_rounding_delta', 15, 2)->default(0);
            $table->decimal('total_amount', 15, 2)->default(0);
            $table->text('vat_breakdown_json')->nullable();
            $table->text('lines_json')->nullable();
            $table->string('void_reason', 255)->nullable();
            $table->string('issued_by_user_id', 36)->nullable();
            $table->text('raw_request_payload')->nullable();
            $table->text('raw_device_response')->nullable();
            $table->string('transmission_status', 20)->default('Pending');
            $table->timestamp('emitted_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->foreign('original_emission_id')->references('id')->on('fiscal_receipt_emissions')->nullOnDelete();
            $table->index(['tenant_id', 'fiscal_device_id', 'emitted_at'], 'fre_tenant_device_emitted');
            $table->index(['tenant_id', 'document_type'], 'fre_tenant_type');
            $table->index(['tenant_id', 'pos_order_id'], 'fre_tenant_order');
            $table->index(['tenant_id', 'original_emission_id'], 'fre_tenant_original');
        });

        Schema::create('daily_corrispettivi_closures', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('fiscal_device_id')->constrained('fiscal_printer_devices')->cascadeOnDelete();
            $table->date('closure_date');
            $table->unsignedInteger('z_report_number');
            $table->unsignedInteger('receipts_count')->default(0);
            $table->unsignedInteger('voids_count')->default(0);
            $table->unsignedInteger('returns_count')->default(0);
            $table->decimal('total_cash', 15, 2)->default(0);
            $table->decimal('total_electronic_payment', 15, 2)->default(0);
            $table->decimal('total_amount', 15, 2)->default(0);
            $table->text('total_vat_breakdown_json')->nullable();
            $table->text('raw_z_xml_payload')->nullable();
            $table->string('ade_transmission_id', 100)->nullable();
            $table->string('transmission_status', 20)->default('Pending');
            $table->string('rejection_reason', 500)->nullable();
            $table->uuid('corrispettivi_register_entry_id')->nullable();
            $table->uuid('journal_entry_id')->nullable();
            $table->foreignUuid('closed_by_user_id')->nullable()->constrained('users')->nullOnDelete();
            $table->timestamp('closed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'fiscal_device_id', 'closure_date'], 'dcc_device_day_unique');
            $table->index(['tenant_id', 'closure_date'], 'dcc_tenant_date');
            $table->index(['tenant_id', 'transmission_status'], 'dcc_tenant_status');
        });

        Schema::create('payment_terminal_transactions', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('pos_order_id')->nullable()->constrained('pos_sales')->nullOnDelete();
            $table->foreignUuid('fiscal_device_id')->constrained('fiscal_printer_devices')->cascadeOnDelete();
            $table->string('provider', 30);
            $table->decimal('amount', 15, 2);
            $table->string('currency', 3)->default('CHF');
            $table->string('status', 20)->default('Initiated');
            $table->string('terminal_reference_id', 100)->nullable();
            $table->string('authorization_code', 40)->nullable();
            $table->string('masked_pan', 25)->nullable();
            $table->string('card_brand', 30)->nullable();
            $table->text('qr_payload')->nullable();
            $table->text('raw_request')->nullable();
            $table->text('raw_response')->nullable();
            $table->timestamp('completed_at')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'fiscal_device_id', 'status'], 'ptt_tenant_device_status');
            $table->index(['tenant_id', 'pos_order_id'], 'ptt_tenant_order');
            $table->unique(['provider', 'terminal_reference_id'], 'ptt_provider_reference_unique');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('payment_terminal_transactions');
        Schema::dropIfExists('daily_corrispettivi_closures');
        Schema::dropIfExists('fiscal_receipt_emissions');
        Schema::dropIfExists('fiscal_printer_devices');
    }
};
