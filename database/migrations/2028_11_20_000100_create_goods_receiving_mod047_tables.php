<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #340 (Mod 047) — goods receipt and incoming quality control against a purchase order: the receipt (supplier DDT, carrier, package condition),
 * its lines with the delivery tolerance outcome and the quarantine routing, the lot / serial / expiry characteristics, the tolerance settings
 * (tenant, supplier, item, order line) and the incoming quality-control protocols (item, item category, supplier).
 * The legacy `goods_receipts` table belongs to the purchasing API of the app, so this module owns the `goods_receiving_*` tables. Posting goes through
 * the procurement receipt (stock ledger, GR/IR accrual, order status): the ids of the procurement receipts are kept on the receipt and its lines.
 * Tenant isolation is the application level TenantScope. JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->receipts();
        $this->lines();
        $this->tracking();
        $this->toleranceSettings();
        $this->qcRules();
    }

    public function down(): void
    {
        foreach (['goods_receiving_qc_rules', 'goods_receiving_tolerance_settings', 'goods_receiving_tracking', 'goods_receiving_lines', 'goods_receiving_receipts'] as $table) {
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

    private function receipts(): void
    {
        if (Schema::hasTable('goods_receiving_receipts')) {
            return;
        }

        Schema::create('goods_receiving_receipts', function (Blueprint $table): void {
            $this->base($table);
            $table->string('receipt_number', 40);
            $table->foreignUuid('purchase_order_id')->constrained('purchase_orders')->restrictOnDelete();
            $table->uuid('supplier_id');
            $table->uuid('warehouse_id')->nullable();
            $table->string('supplier_ddt_number', 80);
            $table->date('supplier_ddt_date')->nullable();
            $table->date('physical_arrival_date');
            $table->string('carrier_name', 160)->nullable();
            $table->string('tracking_number', 120)->nullable();
            $table->unsignedInteger('package_count')->default(1);
            $table->string('package_condition', 24)->default('intact');
            $table->text('package_condition_notes')->nullable();
            $table->string('status', 32)->default('draft');
            // Buyer authorisation of an out-of-tolerance delivery: "approved" lets the receiver post, "rejected" asks for a correction.
            $table->string('tolerance_decision', 12)->nullable();
            $table->uuid('tolerance_approved_by')->nullable();
            $table->dateTime('tolerance_approved_at')->nullable();
            $table->text('tolerance_approval_notes')->nullable();
            $table->uuid('tolerance_rejected_by')->nullable();
            $table->dateTime('tolerance_rejected_at')->nullable();
            $table->text('tolerance_rejection_notes')->nullable();
            $table->json('tolerance_warnings')->nullable();
            $table->dateTime('internal_voucher_generated_at')->nullable();
            $table->dateTime('posted_at')->nullable();
            $table->uuid('posted_by')->nullable();
            // Procurement receipts (stock ledger, GR/IR) created when the receipt is posted: one for the free stock, one for the quarantined goods.
            $table->json('purchase_receipt_ids')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'receipt_number'], 'grr_number_uq');
            $table->index(['tenant_id', 'status'], 'grr_status_idx');
            $table->index(['tenant_id', 'purchase_order_id'], 'grr_po_idx');
            $table->index(['tenant_id', 'supplier_ddt_number'], 'grr_ddt_idx');
            $table->index(['tenant_id', 'physical_arrival_date'], 'grr_arrival_idx');
        });
    }

    private function lines(): void
    {
        if (Schema::hasTable('goods_receiving_lines')) {
            return;
        }

        Schema::create('goods_receiving_lines', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('goods_receipt_id')->constrained('goods_receiving_receipts')->cascadeOnDelete();
            $table->foreignUuid('purchase_order_line_id')->constrained('purchase_order_lines')->restrictOnDelete();
            $table->unsignedInteger('line_number')->default(1);
            // Stock item of the catalogue entry of the order line; null for a service or a non-stock purchase.
            $table->uuid('item_id')->nullable();
            $table->decimal('ordered_quantity', 14, 4)->default(0);
            $table->decimal('previously_received_quantity', 14, 4)->default(0);
            $table->decimal('received_quantity', 14, 4)->default(0);
            $table->decimal('accepted_quantity', 14, 4)->default(0);
            $table->decimal('quarantined_quantity', 14, 4)->default(0);
            $table->decimal('rejected_quantity', 14, 4)->default(0);
            $table->string('unit_of_measure', 16)->nullable();
            $table->string('tolerance_status', 32)->default('within_tolerance');
            $table->decimal('variance_pct', 10, 4)->default(0);
            $table->decimal('over_delivery_pct_applied', 8, 2)->default(0);
            $table->decimal('under_delivery_pct_applied', 8, 2)->default(0);
            $table->string('enforcement_mode', 32)->default('warn');
            // A final delivery closes the order line: only then does the under-delivery tolerance apply.
            $table->boolean('is_final_delivery')->default(false);
            $table->boolean('requires_quality_control')->default(false);
            $table->string('quality_status', 24)->default('not_required');
            $table->uuid('quality_inspection_id')->nullable();
            $table->decimal('quality_released_quantity', 14, 4)->default(0);
            $table->dateTime('quality_resolved_at')->nullable();
            $table->uuid('quality_resolved_by')->nullable();
            $table->text('quality_resolution_notes')->nullable();
            $table->json('purchase_receipt_line_ids')->nullable();
            $table->uuid('destination_location_id')->nullable();
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'goods_receipt_id'], 'grl_receipt_idx');
            $table->index(['tenant_id', 'purchase_order_line_id'], 'grl_poline_idx');
            $table->index(['tenant_id', 'quality_status'], 'grl_quality_idx');
        });
    }

    private function tracking(): void
    {
        if (Schema::hasTable('goods_receiving_tracking')) {
            return;
        }

        Schema::create('goods_receiving_tracking', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('goods_receipt_line_id')->constrained('goods_receiving_lines')->cascadeOnDelete();
            $table->string('lot_number', 80)->nullable();
            $table->string('serial_number', 120)->nullable();
            $table->date('expiration_date')->nullable();
            $table->date('manufacturing_date')->nullable();
            $table->decimal('quantity', 14, 4)->default(1);
            $table->uuid('storage_location_id')->nullable();
            $this->audit($table);

            $table->index(['tenant_id', 'goods_receipt_line_id'], 'grt_line_idx');
            $table->index(['tenant_id', 'serial_number'], 'grt_serial_idx');
        });
    }

    private function toleranceSettings(): void
    {
        if (Schema::hasTable('goods_receiving_tolerance_settings')) {
            return;
        }

        Schema::create('goods_receiving_tolerance_settings', function (Blueprint $table): void {
            $this->base($table);
            // tenant (scope_id null), supplier, item (stock item) or purchase_order_line.
            $table->string('scope_type', 24);
            $table->uuid('scope_id')->nullable();
            $table->decimal('over_delivery_tolerance_pct', 6, 2)->default(0);
            $table->decimal('under_delivery_tolerance_pct', 6, 2)->default(0);
            $table->string('enforcement_mode', 32)->default('warn');
            $this->audit($table);

            $table->index(['tenant_id', 'scope_type', 'scope_id'], 'grts_scope_idx');
        });
    }

    private function qcRules(): void
    {
        if (Schema::hasTable('goods_receiving_qc_rules')) {
            return;
        }

        Schema::create('goods_receiving_qc_rules', function (Blueprint $table): void {
            $this->base($table);
            // item (stock item), item_category (stock item category) or supplier.
            $table->string('scope_type', 24);
            $table->uuid('scope_id');
            $table->boolean('is_required')->default(true);
            $table->text('notes')->nullable();
            $this->audit($table);

            $table->unique(['tenant_id', 'scope_type', 'scope_id'], 'grqc_scope_uq');
        });
    }
};
