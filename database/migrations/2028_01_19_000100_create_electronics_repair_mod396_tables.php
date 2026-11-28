<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #642 (Mod 396) — smartphone, PC and electronics repair shops: IMEI / TAC intake, the encrypted ephemeral unlock credentials with the
 * GDPR / nLPD auto-wipe and its immutable log, the 20 point diagnostic checklists, OEM / OLED part quality variants with drawer stock and
 * supplier RMA, loaner devices, microscope photo quotes approved by a public token link, B2B microsoldering dealers, the unclaimed-device
 * reminder ladder and the used-device buyback records.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data).
 * Dialect-agnostic (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->reference();
        $this->loanersAndDealers();
        $this->tickets();
        $this->checklistsAndParts();
        $this->quotesAndOrders();
        $this->remindersAndBuyback();
        $this->wipeLog();
    }

    public function down(): void
    {
        foreach ([
            'erepair_gdpr_wipe_logs', 'erepair_buyback_records', 'erepair_unclaimed_reminders', 'erepair_b2b_dealer_orders', 'erepair_microscope_quote_photos',
            'erepair_supplier_rma_claims', 'erepair_ticket_parts', 'erepair_part_quality_variants', 'erepair_diagnostic_checklists', 'erepair_tickets',
            'erepair_b2b_dealer_accounts', 'erepair_loaner_devices', 'erepair_tac_models',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function reference(): void
    {
        if (Schema::hasTable('erepair_tac_models')) {
            return;
        }

        Schema::create('erepair_tac_models', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('tac', 8);
            $table->string('brand', 60);
            $table->string('model', 120);
            $table->string('device_type', 20)->default('SMARTPHONE');
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'tac'], 'ertac_tenant_tac_uq');
            $table->index('tac', 'ertac_tac_ix');
        });
    }

    private function loanersAndDealers(): void
    {
        if (! Schema::hasTable('erepair_loaner_devices')) {
            Schema::create('erepair_loaner_devices', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('label', 80);
                $table->string('device_type', 20)->default('SMARTPHONE');
                $table->string('imei_or_serial', 40);
                $table->string('condition', 20)->default('GOOD');
                $table->decimal('deposit_amount', 12, 2)->default(0);
                $table->boolean('is_active')->default(true);
                $table->uuid('current_ticket_id')->nullable();
                $table->timestamp('assigned_at')->nullable();
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'imei_or_serial'], 'erloan_tenant_serial_uq');
                $table->index(['tenant_id', 'current_ticket_id'], 'erloan_ticket_ix');
            });
        }

        if (! Schema::hasTable('erepair_b2b_dealer_accounts')) {
            Schema::create('erepair_b2b_dealer_accounts', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('name', 160);
                $table->string('vat_number', 40)->nullable();
                $table->string('email', 160)->nullable();
                $table->string('phone', 40)->nullable();
                $table->string('price_tier', 20)->default('STANDARD');
                $table->decimal('discount_percent', 6, 2)->default(0);
                $table->string('currency', 3)->default('EUR');
                $table->boolean('is_active')->default(true);
                $table->text('notes')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'name'], 'erdealer_tenant_name_uq');
            });
        }
    }

    private function tickets(): void
    {
        if (Schema::hasTable('erepair_tickets')) {
            return;
        }

        Schema::create('erepair_tickets', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->string('ticket_number', 30);
            $table->string('tracking_token', 64)->unique();
            $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('customer_name', 160);
            $table->string('customer_phone', 40)->nullable();
            $table->string('customer_email', 160)->nullable();
            $table->string('customer_locale', 5)->default('it');
            $table->string('notify_channel', 20)->default('sms');
            $table->string('device_type', 20)->default('SMARTPHONE');
            $table->string('device_brand', 60)->nullable();
            $table->string('device_model', 120)->nullable();
            $table->string('imei_or_serial', 40);
            $table->boolean('imei_valid')->default(false);
            $table->string('fmi_status', 20)->default('UNKNOWN');
            $table->string('damage_type', 30)->default('OTHER');
            $table->text('problem_description')->nullable();
            $table->boolean('liquid_damage_no_warranty')->default(false);
            $table->boolean('untestable_on_intake_blank_screen')->default(false);
            $table->text('ephemeral_encrypted_passcode')->nullable();
            $table->text('ephemeral_encrypted_pattern')->nullable();
            $table->boolean('auto_wipe_on_pickup')->default(true);
            $table->timestamp('passcode_wiped_at')->nullable();
            $table->string('esd_tray_number', 20)->nullable();
            $table->foreignUuid('loaner_device_id')->nullable()->constrained('erepair_loaner_devices')->nullOnDelete();
            $table->longText('customer_signature_data')->nullable();
            $table->timestamp('estimated_completion_at')->nullable();
            $table->unsignedSmallInteger('promised_minutes')->nullable();
            $table->string('status', 30)->default('intake');
            $table->decimal('quoted_amount', 12, 2)->default(0);
            $table->decimal('extra_quote_amount', 12, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->foreignUuid('b2b_dealer_account_id')->nullable()->constrained('erepair_b2b_dealer_accounts')->nullOnDelete();
            $table->uuid('invoice_id')->nullable();
            $table->timestamp('intake_at')->nullable();
            $table->timestamp('ready_at')->nullable();
            $table->timestamp('delivered_at')->nullable();
            $table->string('created_by', 36)->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'ticket_number'], 'ertk_tenant_number_uq');
            $table->index(['tenant_id', 'status'], 'ertk_status_ix');
            $table->index(['tenant_id', 'imei_or_serial'], 'ertk_imei_ix');
            $table->index(['tenant_id', 'invoice_id'], 'ertk_invoice_ix');
            $table->index(['tenant_id', 'ready_at'], 'ertk_ready_ix');
        });
    }

    private function checklistsAndParts(): void
    {
        if (! Schema::hasTable('erepair_diagnostic_checklists')) {
            Schema::create('erepair_diagnostic_checklists', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ticket_id')->constrained('erepair_tickets')->cascadeOnDelete();
                $table->string('phase', 20);
                $table->json('results');
                $table->unsignedTinyInteger('battery_health_percent')->nullable();
                $table->text('cosmetic_notes')->nullable();
                $table->boolean('bypassed')->default(false);
                $table->string('bypass_reason', 255)->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->string('completed_by', 36)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['ticket_id', 'phase'], 'erchk_ticket_phase_uq');
                $table->index(['tenant_id', 'ticket_id'], 'erchk_tenant_ticket_ix');
            });
        }

        if (! Schema::hasTable('erepair_part_quality_variants')) {
            Schema::create('erepair_part_quality_variants', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('product_id')->nullable()->constrained('products')->nullOnDelete();
                $table->string('sku', 60);
                $table->string('barcode', 64)->nullable();
                $table->string('part_name', 160);
                $table->string('brand', 60)->nullable();
                $table->string('device_model', 120);
                $table->string('quality_tier', 30);
                $table->string('drawer_bin', 30)->nullable();
                $table->integer('stock_quantity')->default(0);
                $table->integer('reorder_level')->default(0);
                $table->decimal('retail_price', 12, 2)->default(0);
                $table->decimal('b2b_price', 12, 2)->default(0);
                $table->decimal('unit_cost', 12, 2)->default(0);
                $table->unsignedSmallInteger('supplier_warranty_months')->default(0);
                $table->string('supplier_name', 160)->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'sku'], 'erpart_tenant_sku_uq');
                $table->index(['tenant_id', 'device_model', 'quality_tier'], 'erpart_model_tier_ix');
                $table->index(['tenant_id', 'barcode'], 'erpart_barcode_ix');
            });
        }

        if (! Schema::hasTable('erepair_ticket_parts')) {
            Schema::create('erepair_ticket_parts', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ticket_id')->constrained('erepair_tickets')->cascadeOnDelete();
                $table->foreignUuid('variant_id')->nullable()->constrained('erepair_part_quality_variants')->nullOnDelete();
                $table->string('barcode', 64)->nullable();
                $table->string('description', 160);
                $table->string('quality_tier', 30)->nullable();
                $table->string('serial_or_batch', 80)->nullable();
                $table->unsignedInteger('quantity')->default(1);
                $table->decimal('unit_price', 12, 2)->default(0);
                $table->boolean('is_defective')->default(false);
                $table->string('defect_note', 255)->nullable();
                $table->boolean('stock_deducted')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'ticket_id'], 'ertp_ticket_ix');
            });
        }

        if (! Schema::hasTable('erepair_supplier_rma_claims')) {
            Schema::create('erepair_supplier_rma_claims', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ticket_part_id')->constrained('erepair_ticket_parts')->cascadeOnDelete();
                $table->string('rma_number', 40);
                $table->string('supplier_name', 160);
                $table->string('status', 20)->default('OPEN');
                $table->string('reason', 255)->nullable();
                $table->string('tracking_code', 80)->nullable();
                $table->string('credit_note_reference', 80)->nullable();
                $table->decimal('credit_amount', 12, 2)->nullable();
                $table->timestamp('shipped_at')->nullable();
                $table->timestamp('resolved_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'rma_number'], 'errma_tenant_number_uq');
                $table->index(['tenant_id', 'status'], 'errma_status_ix');
            });
        }
    }

    private function quotesAndOrders(): void
    {
        if (! Schema::hasTable('erepair_microscope_quote_photos')) {
            Schema::create('erepair_microscope_quote_photos', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ticket_id')->constrained('erepair_tickets')->cascadeOnDelete();
                $table->string('photo_path', 255);
                $table->string('finding', 255)->nullable();
                $table->decimal('quote_delta', 12, 2)->default(0);
                $table->string('approval_token', 64)->unique();
                $table->string('status', 20)->default('pending');
                $table->string('sent_channel', 20)->nullable();
                $table->timestamp('sent_at')->nullable();
                $table->timestamp('expires_at')->nullable();
                $table->timestamp('responded_at')->nullable();
                $table->string('responded_ip', 45)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'ticket_id', 'status'], 'ermq_ticket_status_ix');
            });
        }

        if (! Schema::hasTable('erepair_b2b_dealer_orders')) {
            Schema::create('erepair_b2b_dealer_orders', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('dealer_account_id')->constrained('erepair_b2b_dealer_accounts')->cascadeOnDelete();
                $table->foreignUuid('ticket_id')->nullable()->constrained('erepair_tickets')->nullOnDelete();
                $table->string('order_number', 30);
                $table->string('service_type', 30);
                $table->string('device_label', 160);
                $table->string('serial_or_imei', 40)->nullable();
                $table->text('fault_description')->nullable();
                $table->decimal('list_price', 12, 2)->default(0);
                $table->decimal('price', 12, 2)->default(0);
                $table->string('currency', 3)->default('EUR');
                $table->string('status', 20)->default('SUBMITTED');
                $table->string('billing_month', 7)->nullable();
                $table->timestamp('billed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'order_number'], 'erdord_tenant_number_uq');
                $table->index(['tenant_id', 'dealer_account_id', 'billing_month'], 'erdord_billing_ix');
            });
        }
    }

    private function remindersAndBuyback(): void
    {
        if (! Schema::hasTable('erepair_unclaimed_reminders')) {
            Schema::create('erepair_unclaimed_reminders', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('ticket_id')->constrained('erepair_tickets')->cascadeOnDelete();
                $table->unsignedSmallInteger('days_threshold');
                $table->string('channel', 20);
                $table->string('status', 20)->default('SENT');
                $table->timestamp('sent_at')->nullable();
                $table->string('error', 255)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['ticket_id', 'days_threshold', 'channel'], 'erur_ticket_days_uq');
                $table->index(['tenant_id', 'ticket_id'], 'erur_tenant_ticket_ix');
            });
        }

        if (! Schema::hasTable('erepair_buyback_records')) {
            Schema::create('erepair_buyback_records', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('deed_number', 30);
                $table->foreignUuid('contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('seller_name', 160);
                $table->string('seller_tax_code', 40)->nullable();
                $table->string('seller_document', 80)->nullable();
                $table->string('seller_address', 255)->nullable();
                $table->string('device_type', 20)->default('SMARTPHONE');
                $table->string('device_brand', 60)->nullable();
                $table->string('device_model', 120)->nullable();
                $table->string('imei_or_serial', 40);
                $table->boolean('imei_valid')->default(false);
                $table->string('condition', 20)->default('BROKEN');
                $table->string('fmi_status', 20)->default('UNKNOWN');
                $table->decimal('purchase_price', 12, 2);
                $table->decimal('expected_resale_price', 12, 2)->nullable();
                $table->string('currency', 3)->default('EUR');
                $table->string('purpose', 20)->default('REFURBISH');
                $table->string('vat_regime', 20)->default('MARGIN_ART_36');
                $table->timestamp('purchased_at');
                $table->string('created_by', 36)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'deed_number'], 'erbb_tenant_deed_uq');
                $table->index(['tenant_id', 'imei_or_serial'], 'erbb_imei_ix');
            });
        }
    }

    private function wipeLog(): void
    {
        if (Schema::hasTable('erepair_gdpr_wipe_logs')) {
            return;
        }

        Schema::create('erepair_gdpr_wipe_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->uuid('ticket_id');
            $table->string('event', 20);
            $table->string('trigger', 30);
            $table->boolean('had_passcode')->default(false);
            $table->boolean('had_pattern')->default(false);
            $table->string('proof_hash', 64);
            $table->string('actor_id', 36)->nullable();
            $table->timestamp('occurred_at');
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'ticket_id'], 'ergw_ticket_ix');
        });
    }
};
