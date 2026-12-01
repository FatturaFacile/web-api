<?php

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    public function up(): void
    {
        Schema::create('vehicle_tare_registries', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->string('license_plate', 32);
            $table->string('country_code', 8)->default('IT');
            $table->string('vehicle_description')->nullable();
            $table->decimal('tare_kg', 12, 3);
            $table->timestamp('last_verified_at')->nullable();
            $table->timestamps();

            $table->unique(['tenant_id', 'license_plate']);
        });

        Schema::create('lme_daily_quotes', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->date('quote_date');
            $table->string('metal_code', 16); // CU, AL, NI, ZN, PB, FE
            $table->string('metal_name', 64);
            $table->decimal('price_usd_per_ton', 14, 4);
            $table->decimal('eur_usd_rate', 12, 6);
            $table->decimal('eur_chf_rate', 12, 6);
            $table->boolean('is_manual_override')->default(false);
            $table->string('source', 32)->default('LME_OFFICIAL');
            $table->timestamps();

            $table->unique(['tenant_id', 'quote_date', 'metal_code']);
        });

        Schema::create('metal_fixing_contracts', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->string('contract_number', 64);
            $table->uuid('supplier_id')->nullable()->index();
            $table->string('supplier_name');
            $table->string('metal_code', 16);
            $table->decimal('locked_tonnage', 12, 4);
            $table->decimal('consumed_tonnage', 12, 4)->default(0);
            $table->decimal('fixed_price_per_ton', 14, 4);
            $table->string('currency', 3)->default('EUR');
            $table->date('valid_from');
            $table->date('valid_until');
            $table->string('status', 24)->default('ACTIVE'); // ACTIVE, EXHAUSTED, EXPIRED, CANCELLED
            $table->timestamps();

            $table->unique(['tenant_id', 'contract_number']);
        });

        Schema::create('weighbridge_tickets', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->string('ticket_number', 64);
            $table->string('direction', 16)->default('INBOUND'); // INBOUND, OUTBOUND
            $table->string('status', 24)->default('FIRST_WEIGH'); // FIRST_WEIGH, COMPLETED, INVOICED, CANCELLED
            $table->string('license_plate', 32);
            $table->string('driver_name')->nullable();
            $table->uuid('supplier_id')->nullable()->index();
            $table->string('supplier_name')->nullable();
            $table->boolean('is_private_seller')->default(false);
            $table->decimal('gross_kg', 12, 3);
            $table->decimal('tare_kg', 12, 3)->default(0);
            $table->decimal('net_kg', 12, 3)->default(0);
            $table->decimal('payable_net_kg', 12, 3)->default(0);
            $table->string('weigh_mode', 24)->default('TWO_PASS'); // TWO_PASS, SINGLE_PASS_TARE
            $table->string('scale_id', 64)->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->decimal('total_amount', 14, 2)->default(0);
            $table->uuid('invoice_id')->nullable()->index();
            $table->timestamp('first_weigh_at')->nullable();
            $table->timestamp('second_weigh_at')->nullable();
            $table->text('notes')->nullable();
            $table->timestamps();

            $table->unique(['tenant_id', 'ticket_number']);
        });

        Schema::create('weighbridge_ticket_items', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('weighbridge_ticket_id')->index();
            $table->string('metal_code', 16);
            $table->string('grade_code', 32);
            $table->string('cer_code', 16)->nullable(); // EER/CER waste code e.g. 17 04 01
            $table->decimal('gross_item_kg', 12, 3);
            $table->decimal('impurity_deduction_pct', 5, 2)->default(0); // Sterro %
            $table->decimal('yield_pct', 5, 2)->default(100); // Recovery yield % (e.g. cable copper)
            $table->decimal('payable_kg', 12, 3);
            $table->string('pricing_source', 24)->default('LME_SPOT'); // LME_SPOT, FIXING_CONTRACT, MANUAL
            $table->uuid('fixing_contract_id')->nullable()->index();
            $table->decimal('unit_price_per_kg', 12, 4);
            $table->decimal('line_total', 14, 2);
            $table->string('inspection_grade', 32)->default('STANDARD');
            $table->text('inspection_notes')->nullable();
            $table->timestamps();

            $table->foreign('weighbridge_ticket_id')
                ->references('id')
                ->on('weighbridge_tickets')
                ->onDelete('cascade');
        });

        Schema::create('weighbridge_ticket_photos', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->uuid('weighbridge_ticket_id')->index();
            $table->string('camera_id', 64)->nullable();
            $table->string('photo_type', 32)->default('LOAD_INSPECTION'); // ENTRY, LOAD_INSPECTION, EXIT, PLATE
            $table->string('file_path');
            $table->timestamp('captured_at')->nullable();
            $table->timestamps();

            $table->foreign('weighbridge_ticket_id')
                ->references('id')
                ->on('weighbridge_tickets')
                ->onDelete('cascade');
        });

        Schema::create('scrap_purchase_receipts', function (Blueprint $table) {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->index();
            $table->string('receipt_number', 64);
            $table->uuid('weighbridge_ticket_id')->index();
            $table->string('seller_full_name');
            $table->string('seller_tax_code', 32)->nullable();
            $table->string('id_document_type', 32); // ID_CARD, PASSPORT, DRIVING_LICENSE
            $table->string('id_document_number', 64);
            $table->string('id_issuing_authority', 128)->nullable();
            $table->string('id_document_photo_path')->nullable();
            $table->boolean('id_verified')->default(false);
            $table->timestamp('id_verified_at')->nullable();
            $table->string('waste_origin_declaration');
            $table->string('payment_method', 24); // CASH, BANK_TRANSFER, CHEQUE
            $table->string('currency', 3)->default('EUR');
            $table->decimal('total_amount', 14, 2);
            $table->boolean('aml_compliant')->default(true);
            $table->timestamps();

            $table->unique(['tenant_id', 'receipt_number']);
            $table->foreign('weighbridge_ticket_id')
                ->references('id')
                ->on('weighbridge_tickets')
                ->onDelete('cascade');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('scrap_purchase_receipts');
        Schema::dropIfExists('weighbridge_ticket_photos');
        Schema::dropIfExists('weighbridge_ticket_items');
        Schema::dropIfExists('weighbridge_tickets');
        Schema::dropIfExists('metal_fixing_contracts');
        Schema::dropIfExists('lme_daily_quotes');
        Schema::dropIfExists('vehicle_tare_registries');
    }
};
