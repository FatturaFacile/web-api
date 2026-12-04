<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 234 (issue #480) — returnable transport items (RTI): container types and serialized units (IBC, cable reels, racks, KLT, Gitterbox, pool pallets), the
 * custody ledger with its FIFO allocations, the balances per counterparty, free-days / demurrage rules, sanitation and ADR inspection cycles, demurrage and
 * buyout billings, empty pickup requests and the token links of the customer statement portal. Every table has a nullable tenant_id (tenant isolation is the
 * application level TenantScope) and the six audit columns. JSON columns instead of JSONB, no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const array TABLES = [
        'rti_portal_links', 'rti_pickup_requests', 'rti_demurrage_billing_lines', 'rti_demurrage_billings', 'rti_sanitation_cycles', 'rti_movement_allocations',
        'rti_customer_custody_balances', 'rti_custody_movements', 'rti_demurrage_free_days_rules', 'rti_serialized_units', 'rti_container_types',
    ];

    public function up(): void
    {
        $this->containerTypes();
        $this->serializedUnits();
        $this->rules();
        $this->movements();
        $this->allocations();
        $this->balances();
        $this->sanitationCycles();
        $this->billings();
        $this->pickupRequests();
        $this->portalLinks();
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function audit(Blueprint $table): void
    {
        $table->uuid('created_by')->nullable();
        $table->uuid('updated_by')->nullable();
        $table->uuid('deleted_by')->nullable();
        $table->timestamps();
        $table->softDeletes();
    }

    private function containerTypes(): void
    {
        if (Schema::hasTable('rti_container_types')) {
            return;
        }

        Schema::create('rti_container_types', function (Blueprint $table): void {
            $this->base($table);
            $table->string('code', 40);
            $table->string('name', 160);
            $table->text('description')->nullable();
            $table->string('category', 30);
            $table->string('tracking_mode', 30);
            $table->string('pool_provider', 40)->nullable();
            $table->decimal('tare_weight_kg', 10, 3)->nullable();
            $table->decimal('capacity_liters', 12, 2)->nullable();
            $table->string('dimensions_cm', 60)->nullable();
            $table->decimal('replacement_value', 14, 2)->default(0);
            $table->string('currency', 3)->default('EUR');
            $table->unsignedSmallInteger('default_free_days')->default(30);
            $table->decimal('default_daily_demurrage_rate', 12, 4)->default(0);
            $table->string('billing_cycle', 20)->default('monthly');
            $table->boolean('requires_sanitation_on_return')->default(false);
            $table->unsignedSmallInteger('max_uses_before_sanitation')->default(1);
            $table->boolean('requires_periodic_inspection')->default(false);
            $table->unsignedSmallInteger('inspection_interval_months')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->unique(['tenant_id', 'code'], 'rti_type_code_uq');
            $table->index(['tenant_id', 'category', 'is_active'], 'rti_type_lookup_idx');
        });
    }

    private function serializedUnits(): void
    {
        if (Schema::hasTable('rti_serialized_units')) {
            return;
        }

        Schema::create('rti_serialized_units', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('rti_container_type_id')->constrained('rti_container_types')->restrictOnDelete();
            $table->string('serial_number', 80);
            $table->string('qr_code', 120)->nullable();
            $table->string('rfid_epc', 64)->nullable();
            $table->string('status', 40)->default('available_clean');
            $table->string('current_holder_type', 20)->default('warehouse');
            $table->uuid('current_holder_id')->nullable();
            $table->uuid('current_warehouse_id')->nullable();
            $table->uuid('last_contained_product_id')->nullable();
            $table->string('last_contained_hazard_class', 40)->nullable();
            $table->json('allergen_flags')->nullable();
            $table->unsignedInteger('total_cycles_count')->default(0);
            $table->unsignedInteger('cycles_since_last_sanitation')->default(0);
            $table->dateTime('last_sanitized_at')->nullable();
            $table->dateTime('next_sanitation_due_at')->nullable();
            $table->dateTime('last_inspection_at')->nullable();
            $table->date('next_inspection_due_at')->nullable();
            $table->dateTime('last_movement_at')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'serial_number'], 'rti_unit_serial_uq');
            $table->unique(['tenant_id', 'rfid_epc'], 'rti_unit_rfid_uq');
            $table->index(['tenant_id', 'qr_code'], 'rti_unit_qr_idx');
            $table->index(['tenant_id', 'status'], 'rti_unit_status_idx');
            $table->index(['tenant_id', 'rti_container_type_id', 'status'], 'rti_unit_type_idx');
            $table->index(['tenant_id', 'current_holder_type', 'current_holder_id'], 'rti_unit_holder_idx');
            $table->index(['tenant_id', 'next_inspection_due_at'], 'rti_unit_inspection_idx');
        });
    }

    private function rules(): void
    {
        if (Schema::hasTable('rti_demurrage_free_days_rules')) {
            return;
        }

        Schema::create('rti_demurrage_free_days_rules', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('rti_container_type_id')->nullable()->constrained('rti_container_types')->cascadeOnDelete();
            $table->string('counterparty_type', 20);
            $table->uuid('counterparty_id')->nullable();
            $table->unsignedSmallInteger('free_days');
            $table->decimal('daily_demurrage_rate', 12, 4);
            $table->unsignedSmallInteger('grace_period_days')->default(0);
            $table->unsignedSmallInteger('buyout_threshold_days')->nullable();
            $table->decimal('replacement_unit_price', 14, 2)->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->date('valid_from')->nullable();
            $table->date('valid_to')->nullable();
            $table->boolean('is_active')->default(true);
            $this->audit($table);

            $table->index(['tenant_id', 'counterparty_type', 'counterparty_id'], 'rti_rule_counterparty_idx');
            $table->index(['tenant_id', 'rti_container_type_id', 'is_active'], 'rti_rule_type_idx');
        });
    }

    private function movements(): void
    {
        if (Schema::hasTable('rti_custody_movements')) {
            return;
        }

        Schema::create('rti_custody_movements', function (Blueprint $table): void {
            $this->base($table);
            $table->string('movement_number', 40);
            $table->string('movement_type', 40);
            $table->foreignUuid('rti_container_type_id')->constrained('rti_container_types')->restrictOnDelete();
            $table->foreignUuid('rti_serialized_unit_id')->nullable()->constrained('rti_serialized_units')->restrictOnDelete();
            $table->decimal('quantity', 14, 3)->default(1);
            $table->string('counterparty_type', 20)->nullable();
            $table->uuid('counterparty_id')->nullable();
            $table->uuid('warehouse_id')->nullable();
            $table->string('linked_document_type', 40)->nullable();
            $table->uuid('linked_document_id')->nullable();
            $table->dateTime('movement_date');
            $table->unsignedSmallInteger('free_days_applied')->default(0);
            $table->unsignedSmallInteger('grace_days_applied')->default(0);
            $table->date('free_until_date')->nullable();
            $table->decimal('daily_demurrage_rate_applied', 12, 4)->default(0);
            $table->unsignedSmallInteger('buyout_threshold_days_applied')->nullable();
            $table->decimal('replacement_unit_price_applied', 14, 2)->nullable();
            $table->string('currency', 3)->default('EUR');
            $table->decimal('remaining_open_quantity', 14, 3)->default(0);
            $table->unsignedInteger('demurrage_billed_days')->default(0);
            $table->boolean('is_fully_closed')->default(false);
            $table->uuid('contained_product_id')->nullable();
            $table->string('hazard_class', 40)->nullable();
            $table->json('allergen_flags')->nullable();
            $table->text('hazard_or_allergen_notes')->nullable();
            $table->uuid('performed_by_user_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'movement_number'], 'rti_movement_number_uq');
            $table->index(['tenant_id', 'movement_type', 'movement_date'], 'rti_movement_type_idx');
            $table->index(['tenant_id', 'counterparty_type', 'counterparty_id', 'rti_container_type_id', 'is_fully_closed'], 'rti_movement_fifo_idx');
            $table->index(['tenant_id', 'rti_serialized_unit_id', 'movement_date'], 'rti_movement_unit_idx');
        });
    }

    private function allocations(): void
    {
        if (Schema::hasTable('rti_movement_allocations')) {
            return;
        }

        Schema::create('rti_movement_allocations', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('outbound_movement_id')->constrained('rti_custody_movements')->cascadeOnDelete();
            $table->foreignUuid('return_movement_id')->constrained('rti_custody_movements')->cascadeOnDelete();
            $table->foreignUuid('rti_container_type_id')->constrained('rti_container_types')->restrictOnDelete();
            $table->decimal('quantity', 14, 3);
            $table->dateTime('outbound_at');
            $table->dateTime('returned_at');
            $table->unsignedInteger('days_held');
            $table->unsignedInteger('already_billed_days')->default(0);
            $table->uuid('billing_id')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'outbound_movement_id'], 'rti_alloc_outbound_idx');
            $table->index(['tenant_id', 'return_movement_id'], 'rti_alloc_return_idx');
            $table->index(['tenant_id', 'billing_id', 'returned_at'], 'rti_alloc_billing_idx');
        });
    }

    private function balances(): void
    {
        if (Schema::hasTable('rti_customer_custody_balances')) {
            return;
        }

        Schema::create('rti_customer_custody_balances', function (Blueprint $table): void {
            $this->base($table);
            $table->string('counterparty_type', 20);
            $table->uuid('counterparty_id');
            $table->foreignUuid('rti_container_type_id')->constrained('rti_container_types')->cascadeOnDelete();
            $table->decimal('quantity_in_custody', 14, 3)->default(0);
            $table->unsignedInteger('serialized_units_count')->default(0);
            $table->decimal('overdue_quantity', 14, 3)->default(0);
            $table->decimal('accrued_unbilled_demurrage', 14, 2)->default(0);
            $table->dateTime('last_movement_at')->nullable();
            $table->dateTime('last_statement_sent_at')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'counterparty_type', 'counterparty_id', 'rti_container_type_id'], 'rti_balance_uq');
        });
    }

    private function sanitationCycles(): void
    {
        if (Schema::hasTable('rti_sanitation_cycles')) {
            return;
        }

        Schema::create('rti_sanitation_cycles', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('rti_serialized_unit_id')->constrained('rti_serialized_units')->cascadeOnDelete();
            $table->string('cycle_type', 40);
            $table->string('status', 30)->default('scheduled');
            $table->uuid('previous_product_id')->nullable();
            $table->string('previous_hazard_or_allergen', 160)->nullable();
            $table->dateTime('started_at')->nullable();
            $table->dateTime('completed_at')->nullable();
            $table->string('certificate_number', 80)->nullable();
            $table->string('performed_by', 160)->nullable();
            $table->date('next_inspection_valid_until')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'rti_serialized_unit_id', 'status'], 'rti_cycle_unit_idx');
            $table->index(['tenant_id', 'status', 'cycle_type'], 'rti_cycle_queue_idx');
        });
    }

    private function billings(): void
    {
        if (! Schema::hasTable('rti_demurrage_billings')) {
            Schema::create('rti_demurrage_billings', function (Blueprint $table): void {
                $this->base($table);
                $table->string('billing_number', 40);
                $table->string('billing_type', 40);
                $table->string('counterparty_type', 20);
                $table->uuid('counterparty_id');
                $table->date('period_start');
                $table->date('period_end');
                $table->string('status', 20)->default('draft');
                $table->decimal('tax_rate', 6, 3)->default(0);
                $table->decimal('total_amount', 14, 2)->default(0);
                $table->string('currency', 3)->default('EUR');
                $table->uuid('generated_invoice_id')->nullable();
                $table->string('generated_invoice_number', 60)->nullable();
                $table->uuid('approved_by_user_id')->nullable();
                $table->dateTime('approved_at')->nullable();
                $table->text('notes')->nullable();
                $this->audit($table);

                $table->unique(['tenant_id', 'billing_number'], 'rti_billing_number_uq');
                $table->index(['tenant_id', 'status', 'billing_type'], 'rti_billing_status_idx');
                $table->index(['tenant_id', 'counterparty_type', 'counterparty_id', 'period_end'], 'rti_billing_counterparty_idx');
            });
        }

        if (! Schema::hasTable('rti_demurrage_billing_lines')) {
            Schema::create('rti_demurrage_billing_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('billing_id')->constrained('rti_demurrage_billings')->cascadeOnDelete();
                $table->uuid('movement_id')->nullable();
                $table->uuid('allocation_id')->nullable();
                $table->uuid('rti_serialized_unit_id')->nullable();
                $table->uuid('rti_container_type_id');
                $table->string('description', 255);
                $table->unsignedInteger('days_held')->default(0);
                $table->unsignedInteger('free_days_deducted')->default(0);
                $table->unsignedInteger('billable_days')->default(0);
                $table->decimal('daily_rate', 12, 4)->default(0);
                $table->decimal('quantity', 14, 3)->default(1);
                $table->decimal('line_total', 14, 2)->default(0);
                $this->audit($table);

                $table->index(['tenant_id', 'billing_id'], 'rti_billing_line_idx');
            });
        }
    }

    private function pickupRequests(): void
    {
        if (Schema::hasTable('rti_pickup_requests')) {
            return;
        }

        Schema::create('rti_pickup_requests', function (Blueprint $table): void {
            $this->base($table);
            $table->string('request_number', 40);
            $table->string('counterparty_type', 20);
            $table->uuid('counterparty_id');
            $table->date('requested_pickup_date');
            $table->string('preferred_time_window', 40)->nullable();
            $table->string('status', 30)->default('pending');
            $table->json('items');
            $table->text('notes')->nullable();
            $table->string('public_token', 64);
            $table->string('route_reference', 80)->nullable();
            $table->date('scheduled_for')->nullable();
            $table->dateTime('completed_at')->nullable();
            $table->string('requested_via', 20)->default('internal');
            $this->audit($table);

            $table->unique(['tenant_id', 'request_number'], 'rti_pickup_number_uq');
            $table->unique('public_token', 'rti_pickup_token_uq');
            $table->index(['tenant_id', 'status', 'requested_pickup_date'], 'rti_pickup_queue_idx');
        });
    }

    private function portalLinks(): void
    {
        if (Schema::hasTable('rti_portal_links')) {
            return;
        }

        Schema::create('rti_portal_links', function (Blueprint $table): void {
            $this->base($table);
            $table->string('counterparty_type', 20);
            $table->uuid('counterparty_id');
            $table->string('token_hash', 64);
            $table->dateTime('expires_at');
            $table->dateTime('last_used_at')->nullable();
            $this->audit($table);

            $table->unique('token_hash', 'rti_portal_token_uq');
            $table->index(['tenant_id', 'counterparty_type', 'counterparty_id'], 'rti_portal_counterparty_idx');
        });
    }
};
