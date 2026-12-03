<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 054 (Issue #341): shelf-life monitoring, customer minimum residual shelf-life agreements and the immutable audit
 * trail of FEFO / shelf-life overrides. Extends the item master and the lot master that already exist; the total shelf
 * life of an item stays in `stock_items.shelf_life_days` and its default minimum residual days in
 * `stock_items.min_remaining_shelf_life_days`.
 */
return new class extends Migration
{
    public function up(): void
    {
        Schema::table('stock_items', function (Blueprint $table): void {
            $table->string('shelf_life_tracking_mode', 20)->default('none');
            $table->decimal('default_min_residual_percent', 5, 2)->nullable();
            $table->unsignedInteger('alert_lead_days')->nullable();
            $table->string('expiry_basis', 20)->default('expiry_date');
        });

        Schema::table('stock_lots', function (Blueprint $table): void {
            $table->date('best_before_date')->nullable();
            $table->date('removal_alert_date')->nullable();
            $table->string('serial_or_sscc', 100)->nullable();
            $table->timestamp('quarantined_at')->nullable();
            $table->string('quarantine_reason', 500)->nullable();
            $table->uuid('quarantine_location_id')->nullable();
            $table->string('last_alert_stage', 20)->nullable();

            $table->index(['tenant_id', 'expiration_date'], 'stock_lots_tenant_expiry_idx');
            $table->index(['tenant_id', 'removal_alert_date'], 'stock_lots_tenant_alert_idx');
        });

        Schema::create('customer_shelf_life_rules', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('customer_id')->nullable();
            $table->string('sales_channel', 20)->nullable();
            $table->uuid('stock_item_id')->nullable();
            $table->uuid('stock_item_category_id')->nullable();
            $table->unsignedInteger('min_residual_days')->nullable();
            $table->decimal('min_residual_percent', 5, 2)->nullable();
            $table->string('enforcement_mode', 30)->default('warn_with_override');
            $table->string('reference_date_type', 20)->default('shipment_date');
            $table->integer('priority')->default(0);
            $table->boolean('is_active')->default(true);
            $table->text('notes')->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->foreign('customer_id')->references('id')->on('contacts')->nullOnDelete();
            $table->foreign('stock_item_id')->references('id')->on('stock_items')->cascadeOnDelete();
            $table->foreign('stock_item_category_id')->references('id')->on('stock_item_categories')->cascadeOnDelete();
            $table->index(['tenant_id', 'customer_id', 'is_active'], 'csl_rules_customer_idx');
            $table->index(['tenant_id', 'sales_channel', 'is_active'], 'csl_rules_channel_idx');
        });

        Schema::create('allocation_override_logs', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->uuid('tenant_id')->nullable()->index();
            $table->uuid('sales_order_id')->nullable()->index();
            $table->uuid('sales_order_line_id')->nullable();
            $table->uuid('pick_list_id')->nullable()->index();
            $table->uuid('pick_line_id')->nullable();
            $table->uuid('stock_item_id')->nullable()->index();
            $table->uuid('product_id')->nullable();
            $table->uuid('selected_lot_id')->nullable()->index();
            $table->uuid('recommended_fefo_lot_id')->nullable();
            $table->string('violation_type', 30);
            $table->string('enforcement_mode', 30);
            $table->string('override_reason_code', 40);
            $table->text('justification_notes');
            $table->integer('calculated_residual_days')->nullable();
            $table->decimal('calculated_residual_percent', 7, 2)->nullable();
            $table->integer('required_residual_days')->nullable();
            $table->decimal('required_residual_percent', 5, 2)->nullable();
            $table->uuid('requested_by_user_id')->nullable();
            $table->uuid('authorized_by_user_id');
            $table->timestamp('authorized_at');
            $table->string('ip_address', 45)->nullable();
            $table->timestamps();
            $table->softDeletes();
            $table->uuid('created_by')->nullable();
            $table->uuid('updated_by')->nullable();
            $table->uuid('deleted_by')->nullable();

            $table->index(['tenant_id', 'authorized_at'], 'alloc_override_logs_tenant_time_idx');
        });
    }

    public function down(): void
    {
        Schema::dropIfExists('allocation_override_logs');
        Schema::dropIfExists('customer_shelf_life_rules');

        Schema::table('stock_lots', function (Blueprint $table): void {
            $table->dropIndex('stock_lots_tenant_expiry_idx');
            $table->dropIndex('stock_lots_tenant_alert_idx');
            $table->dropColumn(['best_before_date', 'removal_alert_date', 'serial_or_sscc', 'quarantined_at', 'quarantine_reason', 'quarantine_location_id', 'last_alert_stage']);
        });

        Schema::table('stock_items', function (Blueprint $table): void {
            $table->dropColumn(['shelf_life_tracking_mode', 'default_min_residual_percent', 'alert_lead_days', 'expiry_basis']);
        });
    }
};
