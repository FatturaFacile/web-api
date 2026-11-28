<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #624 (Mod 378) — eyewear manufacturing, frames and optical components: the collection models with their regulatory data (EU MDR
 * Class I / PPE sunglasses), the caliber grid (lens width, bridge, temple), the colorways and the Model x Colorway x Caliber x Lens variant
 * matrix, the parametric bill of materials, the production lots with their chained subcontracting stages and triangulation transfers, the
 * agent sample bags, the POP display rules, the B2B trade fair orders and the UDI / declaration of conformity records.
 * Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data).
 * Dialect-agnostic (SQLite and PostgreSQL). Idempotent: every table is created only when it does not exist.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->models();
        $this->variants();
        $this->bom();
        $this->lots();
        $this->sampleBags();
        $this->popAndOrders();
        $this->compliance();
    }

    public function down(): void
    {
        foreach ([
            'eyewear_udi_compliance_records', 'eyewear_trade_order_lines', 'eyewear_trade_orders', 'eyewear_pop_display_rules',
            'eyewear_agent_sample_bag_items', 'eyewear_agent_sample_bags', 'eyewear_stage_transfers', 'eyewear_lot_stages', 'eyewear_production_lots',
            'eyewear_parametric_bom_rules', 'eyewear_colorway_variants', 'eyewear_colorways', 'eyewear_caliber_sizes', 'eyewear_collection_models',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function models(): void
    {
        if (! Schema::hasTable('eyewear_collection_models')) {
            Schema::create('eyewear_collection_models', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->uuid('product_id')->nullable();
                $table->string('code', 40);
                $table->string('name', 120);
                $table->string('brand', 80);
                $table->string('collection', 120)->nullable();
                $table->string('regulatory_class', 40);
                $table->string('material', 30);
                $table->string('basic_udi_di', 40)->nullable();
                $table->string('eudamed_reference', 60)->nullable();
                $table->string('iso_standard', 30)->nullable();
                $table->string('country_of_origin', 30)->default('MADE_IN_ITALY');
                $table->string('laser_template_left', 200)->nullable();
                $table->string('laser_template_right', 200)->nullable();
                $table->boolean('is_active')->default(true);
                $table->text('notes')->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'ey_model_code_uq');
                $table->index(['tenant_id', 'is_active'], 'ey_model_active_idx');
            });
        }

        if (! Schema::hasTable('eyewear_caliber_sizes')) {
            Schema::create('eyewear_caliber_sizes', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
                $table->unsignedSmallInteger('lens_width');
                $table->unsignedSmallInteger('bridge');
                $table->unsignedSmallInteger('temple_length');
                $table->decimal('base_curve', 4, 2)->nullable();
                $table->string('label', 20);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['model_id', 'lens_width', 'bridge', 'temple_length'], 'ey_cal_size_uq');
                $table->index(['tenant_id', 'model_id'], 'ey_cal_model_idx');
            });
        }

        if (! Schema::hasTable('eyewear_colorways')) {
            Schema::create('eyewear_colorways', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
                $table->string('code', 20);
                $table->string('name', 80);
                $table->string('front_color', 60)->nullable();
                $table->string('temple_color', 60)->nullable();
                $table->string('front_image_url', 500)->nullable();
                $table->string('three_quarter_image_url', 500)->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['model_id', 'code'], 'ey_color_code_uq');
                $table->index(['tenant_id', 'model_id'], 'ey_color_model_idx');
            });
        }
    }

    private function variants(): void
    {
        if (Schema::hasTable('eyewear_colorway_variants')) {
            return;
        }

        Schema::create('eyewear_colorway_variants', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
            $table->foreignUuid('colorway_id')->constrained('eyewear_colorways')->cascadeOnDelete();
            $table->foreignUuid('caliber_id')->constrained('eyewear_caliber_sizes')->cascadeOnDelete();
            $table->string('lens_type', 30);
            $table->string('sku', 120);
            $table->string('ean13', 13)->nullable();
            $table->string('udi_di', 40)->nullable();
            $table->string('udi_payload', 120)->nullable();
            $table->string('hangtag_barcode', 40)->nullable();
            $table->string('laser_left', 240)->nullable();
            $table->string('laser_right', 240)->nullable();
            $table->string('front_image_url', 500)->nullable();
            $table->string('three_quarter_image_url', 500)->nullable();
            $table->integer('stock_on_hand')->default(0);
            $table->integer('outlet_stock')->default(0);
            $table->date('next_lot_eta')->nullable();
            $table->decimal('unit_price', 12, 2)->default(0);
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'sku'], 'ey_var_sku_uq');
            $table->unique(['model_id', 'colorway_id', 'caliber_id', 'lens_type'], 'ey_var_combo_uq');
            $table->index(['tenant_id', 'hangtag_barcode'], 'ey_var_hangtag_idx');
            $table->index(['tenant_id', 'ean13'], 'ey_var_ean_idx');
        });
    }

    private function bom(): void
    {
        if (Schema::hasTable('eyewear_parametric_bom_rules')) {
            return;
        }

        Schema::create('eyewear_parametric_bom_rules', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
            $table->foreignUuid('colorway_id')->nullable()->constrained('eyewear_colorways')->cascadeOnDelete();
            $table->foreignUuid('caliber_id')->nullable()->constrained('eyewear_caliber_sizes')->cascadeOnDelete();
            $table->string('component_type', 30);
            $table->string('component_code', 80);
            $table->string('description', 200)->nullable();
            $table->uuid('product_id')->nullable();
            $table->decimal('thickness_mm', 5, 2)->nullable();
            $table->decimal('quantity_per_unit', 14, 4)->default(1);
            $table->decimal('yield_factor', 6, 4)->default(1);
            $table->string('unit', 12)->default('PCS');
            $table->string('galvanic_finish', 30)->nullable();
            $table->uuid('surface_treatment_ref')->nullable();
            $table->integer('stock_on_hand')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'model_id'], 'ey_bom_model_idx');
            $table->index(['model_id', 'colorway_id', 'caliber_id'], 'ey_bom_map_idx');
        });
    }

    private function lots(): void
    {
        if (! Schema::hasTable('eyewear_production_lots')) {
            Schema::create('eyewear_production_lots', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
                $table->foreignUuid('colorway_id')->constrained('eyewear_colorways')->cascadeOnDelete();
                $table->foreignUuid('caliber_id')->constrained('eyewear_caliber_sizes')->cascadeOnDelete();
                $table->string('lens_type', 30)->nullable();
                $table->string('reference', 40);
                $table->unsignedInteger('quantity_planned');
                $table->unsignedInteger('quantity_start');
                $table->unsignedInteger('quantity_good')->default(0);
                $table->unsignedInteger('quantity_scrap')->default(0);
                $table->string('status', 20)->default('IN_PRODUCTION');
                $table->string('current_stage', 30)->nullable();
                $table->date('planned_start')->nullable();
                $table->date('eta')->nullable();
                $table->text('requirements')->nullable();
                $table->text('shortfalls')->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'reference'], 'ey_lot_ref_uq');
                $table->index(['tenant_id', 'status'], 'ey_lot_status_idx');
            });
        }

        if (! Schema::hasTable('eyewear_lot_stages')) {
            Schema::create('eyewear_lot_stages', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('lot_id')->constrained('eyewear_production_lots')->cascadeOnDelete();
                $table->unsignedSmallInteger('sequence');
                $table->string('stage', 30);
                $table->foreignUuid('subcontractor_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('status', 15)->default('PENDING');
                $table->unsignedInteger('quantity_in')->default(0);
                $table->unsignedInteger('quantity_out')->default(0);
                $table->unsignedInteger('scrap_quantity')->default(0);
                $table->decimal('scrap_percent', 6, 2)->default(0);
                $table->decimal('expected_scrap_percent', 6, 2)->default(0);
                $table->date('expected_end')->nullable();
                $table->timestamp('started_at')->nullable();
                $table->timestamp('completed_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['lot_id', 'sequence'], 'ey_stage_seq_uq');
                $table->index(['tenant_id', 'subcontractor_contact_id', 'status'], 'ey_stage_wip_idx');
            });
        }

        if (! Schema::hasTable('eyewear_stage_transfers')) {
            Schema::create('eyewear_stage_transfers', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('lot_id')->constrained('eyewear_production_lots')->cascadeOnDelete();
                $table->foreignUuid('from_stage_id')->constrained('eyewear_lot_stages')->cascadeOnDelete();
                $table->foreignUuid('to_stage_id')->nullable()->constrained('eyewear_lot_stages')->nullOnDelete();
                $table->foreignUuid('from_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->foreignUuid('to_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->unsignedInteger('quantity');
                $table->unsignedInteger('scrap_quantity')->default(0);
                $table->string('ddt_type', 20)->default('NONE');
                $table->string('ddt_number', 40)->nullable();
                $table->timestamp('issued_at')->nullable();
                $table->string('notes', 300)->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'lot_id'], 'ey_xfer_lot_idx');
                $table->unique(['tenant_id', 'ddt_number'], 'ey_xfer_ddt_uq');
            });
        }
    }

    private function sampleBags(): void
    {
        if (! Schema::hasTable('eyewear_agent_sample_bags')) {
            Schema::create('eyewear_agent_sample_bags', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('agent_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('reference', 40);
                $table->string('agent_name', 120);
                $table->string('campaign', 30);
                $table->unsignedSmallInteger('campaign_year');
                $table->string('status', 15)->default('OPEN');
                $table->timestamp('assigned_at')->nullable();
                $table->timestamp('reconciled_at')->nullable();
                $table->uuid('outlet_warehouse_id')->nullable();
                $table->string('missing_resolution', 25)->nullable();
                $table->uuid('invoice_id')->nullable();
                $table->decimal('missing_amount', 12, 2)->default(0);
                $table->decimal('commission_deduction', 12, 2)->default(0);
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'reference'], 'ey_bag_ref_uq');
                $table->index(['tenant_id', 'status'], 'ey_bag_status_idx');
            });
        }

        if (! Schema::hasTable('eyewear_agent_sample_bag_items')) {
            Schema::create('eyewear_agent_sample_bag_items', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('bag_id')->constrained('eyewear_agent_sample_bags')->cascadeOnDelete();
                $table->foreignUuid('variant_id')->constrained('eyewear_colorway_variants')->cascadeOnDelete();
                $table->unsignedSmallInteger('tray_number')->default(1);
                $table->string('barcode', 60);
                $table->string('status', 35)->default('IN_CONSIGNMENT');
                $table->decimal('unit_price', 12, 2)->default(0);
                $table->timestamp('resolved_at')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['bag_id', 'barcode'], 'ey_bagitem_barcode_uq');
                $table->index(['tenant_id', 'bag_id', 'tray_number'], 'ey_bagitem_tray_idx');
            });
        }
    }

    private function popAndOrders(): void
    {
        if (! Schema::hasTable('eyewear_pop_display_rules')) {
            Schema::create('eyewear_pop_display_rules', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('code', 40);
                $table->string('display_type', 20);
                $table->unsignedInteger('min_quantity')->default(0);
                $table->decimal('min_amount', 12, 2)->nullable();
                $table->unsignedSmallInteger('min_distinct_models')->nullable();
                $table->unsignedSmallInteger('free_units')->default(1);
                $table->uuid('product_id')->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'ey_pop_code_uq');
            });
        }

        if (! Schema::hasTable('eyewear_trade_orders')) {
            Schema::create('eyewear_trade_orders', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('customer_contact_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('reference', 40);
                $table->string('campaign', 30)->nullable();
                $table->string('status', 15)->default('SUBMITTED');
                $table->unsignedInteger('total_quantity')->default(0);
                $table->decimal('total_amount', 12, 2)->default(0);
                $table->text('pop_assignments')->nullable();
                $table->foreignUuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'reference'], 'ey_order_ref_uq');
                $table->index(['tenant_id', 'campaign'], 'ey_order_campaign_idx');
            });
        }

        if (! Schema::hasTable('eyewear_trade_order_lines')) {
            Schema::create('eyewear_trade_order_lines', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('order_id')->constrained('eyewear_trade_orders')->cascadeOnDelete();
                $table->foreignUuid('variant_id')->nullable()->constrained('eyewear_colorway_variants')->nullOnDelete();
                $table->uuid('pop_rule_id')->nullable();
                $table->string('description', 200)->nullable();
                $table->unsignedInteger('quantity');
                $table->unsignedInteger('ready_quantity')->default(0);
                $table->unsignedInteger('production_quantity')->default(0);
                $table->date('eta')->nullable();
                $table->decimal('unit_price', 12, 2)->default(0);
                $table->boolean('is_free')->default(false);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'order_id'], 'ey_oline_order_idx');
            });
        }
    }

    private function compliance(): void
    {
        if (Schema::hasTable('eyewear_udi_compliance_records')) {
            return;
        }

        Schema::create('eyewear_udi_compliance_records', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('model_id')->constrained('eyewear_collection_models')->cascadeOnDelete();
            $table->string('framework', 20);
            $table->string('standard', 30);
            $table->unsignedTinyInteger('filter_category')->nullable();
            $table->string('declaration_number', 40);
            $table->date('issued_on');
            $table->text('declaration');
            $table->text('udi_labels');
            $table->text('leaflet')->nullable();
            $table->foreignUuid('generated_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'declaration_number'], 'ey_doc_number_uq');
            $table->index(['tenant_id', 'model_id'], 'ey_doc_model_idx');
        });
    }
};
