<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Issue #370 (Mod 124) — workshop and tire shop vertical (Switzerland and Italy): the vehicle registry and its digital service book, the tire hotel
 * (deposits, storage tariffs, put-away in the warehouse bins of the inventory module), the PFU (IT) and vRG (CH) tariff tables, the work orders with
 * their labour and part lines on the bays of the workshop module (bay profiles), the seasonal and inspection campaigns and the vehicle registry lookup
 * cache. Tenant isolation is the application level TenantScope (nullable tenant_id on every row; null rows are global read-only reference data, only on
 * the tariff tables). JSON columns instead of JSONB and no engine specific SQL (SQLite and PostgreSQL).
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->vehicles();
        $this->tariffs();
        $this->bayProfiles();
        $this->deposits();
        $this->workOrders();
        $this->serviceHistory();
        $this->campaigns();
        $this->support();
    }

    public function down(): void
    {
        foreach ([
            'wts_sequences', 'wts_vehicle_lookup_cache', 'wts_campaign_dispatches', 'wts_campaign_runs', 'wts_campaign_settings', 'wts_service_history',
            'wts_work_order_part_lines', 'wts_work_order_labor_lines', 'wts_work_orders', 'wts_tire_deposits', 'wts_bay_profiles', 'wts_ch_disposal_tariffs',
            'wts_pfu_brackets', 'wts_storage_tariffs', 'wts_vehicles',
        ] as $table) {
            Schema::dropIfExists($table);
        }
    }

    private function base(Blueprint $table): void
    {
        $table->uuid('id')->primary();
        $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
    }

    private function vehicles(): void
    {
        if (Schema::hasTable('wts_vehicles')) {
            return;
        }

        Schema::create('wts_vehicles', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('license_plate', 20);
            $table->string('vin_number', 17)->nullable();
            // Position 24 of the Swiss registration certificate (Typenschein), normalised.
            $table->string('swiss_type_approval_code', 40)->nullable();
            $table->string('country_code', 2)->default('CH');
            $table->string('vehicle_class', 20)->default('passenger');
            $table->string('make', 80)->nullable();
            $table->string('model', 120)->nullable();
            $table->string('version', 160)->nullable();
            $table->string('engine_code', 40)->nullable();
            $table->string('fuel_type', 20)->nullable();
            $table->unsignedInteger('kw_power')->nullable();
            $table->date('first_registration_date')->nullable();
            $table->unsignedInteger('current_mileage_km')->nullable();
            $table->date('next_inspection_due_date')->nullable();
            $table->string('next_inspection_rule', 30)->nullable();
            $table->json('approved_tire_sizes_json')->nullable();
            $table->text('digital_service_book_notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'license_plate'], 'wts_veh_plate_uq');
            $table->index(['tenant_id', 'vin_number'], 'wts_veh_vin_idx');
            $table->index(['tenant_id', 'customer_id'], 'wts_veh_customer_idx');
            $table->index(['tenant_id', 'next_inspection_due_date'], 'wts_veh_inspection_idx');
        });
    }

    private function tariffs(): void
    {
        if (! Schema::hasTable('wts_storage_tariffs')) {
            Schema::create('wts_storage_tariffs', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('season', 12);
                $table->decimal('fee_amount', 10, 2);
                $table->string('currency', 3)->default('CHF');
                $table->unsignedSmallInteger('per_months')->default(6);
                $table->string('vat_rate_key', 12)->default('standard');
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'code'], 'wts_stor_tariff_uq');
                $table->index(['tenant_id', 'is_active'], 'wts_stor_tariff_active_idx');
            });
        }

        if (! Schema::hasTable('wts_pfu_brackets')) {
            Schema::create('wts_pfu_brackets', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                // Weight range (min, max] of one tire, in kilograms; the first bracket starts at 0 inclusive.
                $table->decimal('min_weight_kg', 7, 2);
                $table->decimal('max_weight_kg', 7, 2);
                $table->decimal('contribution_amount', 8, 2);
                $table->string('currency', 3)->default('EUR');
                $table->date('valid_from');
                $table->date('valid_to')->nullable();
                $table->string('vat_regime', 12)->default('standard');
                $table->boolean('is_indicative')->default(true);
                $table->string('reference_note', 255)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'valid_from', 'min_weight_kg'], 'wts_pfu_valid_idx');
                $table->unique(['tenant_id', 'code', 'valid_from'], 'wts_pfu_code_uq');
            });
        }

        if (! Schema::hasTable('wts_ch_disposal_tariffs')) {
            Schema::create('wts_ch_disposal_tariffs', function (Blueprint $table): void {
                $this->base($table);
                $table->string('code', 40);
                $table->string('tire_category', 20);
                $table->decimal('amount_per_unit', 8, 2);
                $table->string('currency', 3)->default('CHF');
                $table->date('valid_from');
                $table->date('valid_to')->nullable();
                $table->string('vat_regime', 12)->default('standard');
                $table->boolean('is_indicative')->default(true);
                $table->string('reference_note', 255)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'tire_category', 'valid_from'], 'wts_chd_valid_idx');
                $table->unique(['tenant_id', 'code', 'valid_from'], 'wts_chd_code_uq');
            });
        }
    }

    private function bayProfiles(): void
    {
        if (Schema::hasTable('wts_bay_profiles')) {
            return;
        }

        Schema::create('wts_bay_profiles', function (Blueprint $table): void {
            $this->base($table);
            // The bay of the workshop module (workshop_bays) stays the source of truth; the profile adds the vertical attributes.
            $table->foreignUuid('bay_id')->constrained('workshop_bays')->cascadeOnDelete();
            $table->string('bay_type', 20)->default('mechanic');
            $table->unsignedSmallInteger('capacity')->default(1);
            $table->string('color', 9)->nullable();
            $table->unsignedSmallInteger('sort_order')->default(0);
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'bay_id'], 'wts_bayp_bay_uq');
            $table->index(['tenant_id', 'bay_type'], 'wts_bayp_type_idx');
        });
    }

    private function deposits(): void
    {
        if (Schema::hasTable('wts_tire_deposits')) {
            return;
        }

        Schema::create('wts_tire_deposits', function (Blueprint $table): void {
            $this->base($table);
            $table->string('deposit_code', 30);
            $table->foreignUuid('vehicle_id')->constrained('wts_vehicles')->cascadeOnDelete();
            $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
            $table->string('season_type', 12);
            $table->string('tire_brand', 80)->nullable();
            $table->string('tire_model', 120)->nullable();
            $table->string('tire_size', 30);
            $table->string('dot_code', 12)->nullable();
            $table->decimal('tread_depth_fl_mm', 3, 1)->nullable();
            $table->decimal('tread_depth_fr_mm', 3, 1)->nullable();
            $table->decimal('tread_depth_rl_mm', 3, 1)->nullable();
            $table->decimal('tread_depth_rr_mm', 3, 1)->nullable();
            $table->boolean('with_rims')->default(false);
            $table->string('rim_type', 12)->default('none');
            $table->text('rim_condition_notes')->nullable();
            // Bin of the inventory module (warehouse_bins); the barcode is kept for the labels and the map when the bin is later renamed.
            $table->foreignUuid('warehouse_location_bin_id')->nullable()->constrained('warehouse_bins')->nullOnDelete();
            $table->string('bin_barcode', 100)->nullable();
            $table->foreignUuid('storage_fee_tariff_id')->nullable()->constrained('wts_storage_tariffs')->nullOnDelete();
            $table->string('status', 24)->default('checked_in');
            $table->dateTime('checked_in_at');
            $table->dateTime('picking_requested_at')->nullable();
            $table->dateTime('picking_due_at')->nullable();
            $table->uuid('picking_work_order_id')->nullable();
            $table->dateTime('prepared_at')->nullable();
            $table->dateTime('checked_out_at')->nullable();
            $table->json('warnings_json')->nullable();
            $table->text('notes')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->unique(['tenant_id', 'deposit_code'], 'wts_dep_code_uq');
            $table->index(['tenant_id', 'status'], 'wts_dep_status_idx');
            $table->index(['tenant_id', 'vehicle_id', 'status'], 'wts_dep_vehicle_idx');
            $table->index(['tenant_id', 'customer_id'], 'wts_dep_customer_idx');
            $table->index(['tenant_id', 'warehouse_location_bin_id'], 'wts_dep_bin_idx');
            $table->index(['tenant_id', 'season_type', 'status'], 'wts_dep_season_idx');
        });
    }

    private function workOrders(): void
    {
        if (! Schema::hasTable('wts_work_orders')) {
            Schema::create('wts_work_orders', function (Blueprint $table): void {
                $this->base($table);
                $table->string('order_number', 30);
                $table->foreignUuid('vehicle_id')->constrained('wts_vehicles')->cascadeOnDelete();
                $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->foreignUuid('bay_id')->nullable()->constrained('workshop_bays')->nullOnDelete();
                $table->string('service_kind', 20)->default('mechanic');
                $table->dateTime('scheduled_start')->nullable();
                $table->dateTime('scheduled_end')->nullable();
                $table->unsignedInteger('intake_mileage_km')->nullable();
                $table->unsignedTinyInteger('fuel_level_percentage')->nullable();
                $table->json('walkaround_damage_json')->nullable();
                $table->foreignUuid('courtesy_car_vehicle_id')->nullable()->constrained('wts_vehicles')->nullOnDelete();
                $table->json('technician_time_logs_json')->nullable();
                $table->foreignUuid('linked_tire_deposit_id')->nullable()->constrained('wts_tire_deposits')->nullOnDelete();
                $table->string('status', 20)->default('draft');
                $table->string('country_code', 2)->default('CH');
                $table->string('currency', 3)->default('CHF');
                // Invoice of the invoicing module (sales invoice id): set once, never changed (idempotent conversion).
                $table->uuid('invoice_id')->nullable();
                $table->string('invoice_number', 50)->nullable();
                $table->dateTime('invoiced_at')->nullable();
                $table->text('notes')->nullable();
                $table->uuid('created_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'order_number'], 'wts_wo_number_uq');
                $table->index(['tenant_id', 'status'], 'wts_wo_status_idx');
                $table->index(['tenant_id', 'vehicle_id'], 'wts_wo_vehicle_idx');
                $table->index(['tenant_id', 'bay_id', 'scheduled_start'], 'wts_wo_bay_idx');
                $table->index(['tenant_id', 'courtesy_car_vehicle_id'], 'wts_wo_courtesy_idx');
                $table->index(['tenant_id', 'linked_tire_deposit_id'], 'wts_wo_deposit_idx');
            });
        }

        if (! Schema::hasTable('wts_work_order_labor_lines')) {
            Schema::create('wts_work_order_labor_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('work_order_id')->constrained('wts_work_orders')->cascadeOnDelete();
                $table->string('labor_guide_code', 40)->nullable();
                $table->string('description', 255);
                $table->decimal('hours', 7, 2);
                $table->decimal('hourly_rate', 10, 2);
                $table->decimal('vat_rate', 5, 2);
                $table->uuid('technician_user_id')->nullable();
                $table->unsignedSmallInteger('position')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id'], 'wts_wol_order_idx');
            });
        }

        if (! Schema::hasTable('wts_work_order_part_lines')) {
            Schema::create('wts_work_order_part_lines', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('work_order_id')->constrained('wts_work_orders')->cascadeOnDelete();
                $table->foreignUuid('product_id')->nullable()->constrained('products')->nullOnDelete();
                $table->string('sku', 100)->nullable();
                $table->string('description', 255);
                $table->decimal('quantity', 12, 4);
                $table->decimal('unit_price', 12, 2);
                $table->decimal('vat_rate', 5, 2);
                $table->boolean('is_tire')->default(false);
                $table->boolean('is_new_tire')->default(true);
                $table->decimal('tire_weight_kg', 7, 2)->nullable();
                $table->string('tire_category', 20)->nullable();
                $table->string('batch_lot', 60)->nullable();
                $table->string('stock_reservation_ref', 64)->nullable();
                $table->string('stock_movement_ref', 64)->nullable();
                $table->unsignedSmallInteger('position')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'work_order_id'], 'wts_wop_order_idx');
            });
        }
    }

    private function serviceHistory(): void
    {
        if (Schema::hasTable('wts_service_history')) {
            return;
        }

        Schema::create('wts_service_history', function (Blueprint $table): void {
            $this->base($table);
            $table->foreignUuid('vehicle_id')->constrained('wts_vehicles')->cascadeOnDelete();
            $table->date('entry_date');
            $table->unsignedInteger('mileage_km')->nullable();
            $table->string('entry_type', 20)->default('service');
            $table->foreignUuid('work_order_id')->nullable()->constrained('wts_work_orders')->nullOnDelete();
            $table->json('parts_json')->nullable();
            $table->json('batch_lots_json')->nullable();
            $table->text('technician_notes')->nullable();
            $table->json('next_deadlines_json')->nullable();
            $table->uuid('created_by')->nullable();
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'vehicle_id', 'entry_date'], 'wts_hist_vehicle_idx');
            $table->index(['tenant_id', 'work_order_id'], 'wts_hist_order_idx');
        });
    }

    private function campaigns(): void
    {
        if (! Schema::hasTable('wts_campaign_settings')) {
            Schema::create('wts_campaign_settings', function (Blueprint $table): void {
                $this->base($table);
                $table->boolean('enabled')->default(false);
                $table->json('inspection_windows_json')->nullable();
                $table->json('season_windows_json')->nullable();
                $table->json('season_switch_json')->nullable();
                $table->json('channels_json')->nullable();
                $table->json('template_codes_json')->nullable();
                $table->string('booking_base_url', 255)->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id'], 'wts_camps_tenant_uq');
            });
        }

        if (! Schema::hasTable('wts_campaign_runs')) {
            Schema::create('wts_campaign_runs', function (Blueprint $table): void {
                $this->base($table);
                $table->date('run_date');
                $table->string('trigger', 12)->default('scheduler');
                $table->boolean('dry_run')->default(false);
                $table->unsignedInteger('candidates_count')->default(0);
                $table->unsignedInteger('dispatched_count')->default(0);
                $table->unsignedInteger('skipped_count')->default(0);
                $table->unsignedInteger('failed_count')->default(0);
                $table->dateTime('started_at');
                $table->dateTime('finished_at')->nullable();
                $table->uuid('triggered_by')->nullable();
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'run_date'], 'wts_campr_date_idx');
            });
        }

        if (! Schema::hasTable('wts_campaign_dispatches')) {
            Schema::create('wts_campaign_dispatches', function (Blueprint $table): void {
                $this->base($table);
                $table->foreignUuid('campaign_run_id')->nullable()->constrained('wts_campaign_runs')->nullOnDelete();
                $table->foreignUuid('vehicle_id')->constrained('wts_vehicles')->cascadeOnDelete();
                $table->foreignUuid('deposit_id')->nullable()->constrained('wts_tire_deposits')->nullOnDelete();
                $table->foreignUuid('customer_id')->nullable()->constrained('contacts')->nullOnDelete();
                $table->string('kind', 12);
                $table->unsignedSmallInteger('window_days');
                // The occurrence the reminder is about: the due date (inspection) or the season start (season, e.g. 2027-03-15).
                $table->string('period', 10);
                $table->string('channel', 12)->nullable();
                $table->string('status', 12)->default('pending');
                $table->dateTime('sent_at')->nullable();
                $table->string('booking_link', 600)->nullable();
                $table->string('error', 500)->nullable();
                $table->timestamps();
                $table->softDeletes();

                // One reminder per vehicle, kind, window and occurrence, whatever the channel that carried it.
                $table->unique(['tenant_id', 'vehicle_id', 'kind', 'window_days', 'period'], 'wts_campd_once_uq');
                $table->index(['tenant_id', 'campaign_run_id'], 'wts_campd_run_idx');
                $table->index(['tenant_id', 'status'], 'wts_campd_status_idx');
            });
        }
    }

    private function support(): void
    {
        if (! Schema::hasTable('wts_vehicle_lookup_cache')) {
            Schema::create('wts_vehicle_lookup_cache', function (Blueprint $table): void {
                $this->base($table);
                // plate:TI123456, vin:WVWZZZ..., type:1234
                $table->string('lookup_key', 80);
                $table->string('key_type', 12);
                $table->json('payload');
                $table->string('source', 30);
                $table->dateTime('expires_at');
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'lookup_key'], 'wts_cache_key_uq');
                $table->index(['tenant_id', 'expires_at'], 'wts_cache_exp_idx');
            });
        }

        if (! Schema::hasTable('wts_sequences')) {
            Schema::create('wts_sequences', function (Blueprint $table): void {
                $this->base($table);
                $table->string('sequence_key', 30);
                $table->string('period', 8);
                $table->unsignedInteger('last_number')->default(0);
                $table->timestamps();
                $table->softDeletes();

                $table->unique(['tenant_id', 'sequence_key', 'period'], 'wts_seq_uq');
            });
        }
    }
};
