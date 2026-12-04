<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 237 — freight audit and rating gap-fill: the weight columns of the freight invoice lines (billed, expected and chargeable weight with
 * the variance and the finding), the links to the purchase order and to the delivery note, the volumetric divisor / loading meter weight and
 * the weight tolerance of the carrier (the volumetric and loading meter weights are off while empty), the postcode and loading meters of the transport order, the typed tariff surcharges and the zone master
 * with its postcode prefixes. Dialect-agnostic: identical on SQLite and PostgreSQL. Rows without tenant of the zone tables are the global
 * reference ranges; a company can add its own.
 */
return new class extends Migration
{
    public function up(): void
    {
        $this->carriers();
        $this->transportOrders();
        $this->invoiceLines();
        $this->surcharges();
        $this->zones();
    }

    public function down(): void
    {
        Schema::dropIfExists('tms_zone_prefixes');
        Schema::dropIfExists('tms_zones');
        Schema::dropIfExists('tms_tariff_surcharges');

        $this->dropColumns('tms_freight_invoice_lines', ['billed_weight_kg', 'expected_weight_kg', 'chargeable_weight_kg', 'weight_variance_kg', 'weight_finding', 'purchase_order_id', 'delivery_note_reference']);
        $this->dropColumns('tms_transport_orders', ['origin_country', 'origin_postcode', 'destination_country', 'destination_postcode', 'loading_meters', 'surcharge_types']);
        $this->dropColumns('tms_carriers', ['volumetric_kg_per_cbm', 'ldm_weight_kg', 'weight_tolerance_percent']);
    }

    /**
     * @param  list<string>  $columns
     */
    private function dropColumns(string $table, array $columns): void
    {
        $existing = array_values(array_filter($columns, static fn (string $column): bool => Schema::hasColumn($table, $column)));

        if ($existing !== []) {
            Schema::table($table, static function (Blueprint $blueprint) use ($existing): void {
                $blueprint->dropColumn($existing);
            });
        }
    }

    private function carriers(): void
    {
        if (! Schema::hasTable('tms_carriers') || Schema::hasColumn('tms_carriers', 'volumetric_kg_per_cbm')) {
            return;
        }

        Schema::table('tms_carriers', function (Blueprint $table): void {
            $table->decimal('volumetric_kg_per_cbm', 10, 2)->nullable();
            $table->decimal('ldm_weight_kg', 10, 2)->nullable();
            $table->decimal('weight_tolerance_percent', 6, 2)->default('2');
        });
    }

    private function transportOrders(): void
    {
        if (! Schema::hasTable('tms_transport_orders') || Schema::hasColumn('tms_transport_orders', 'origin_postcode')) {
            return;
        }

        Schema::table('tms_transport_orders', function (Blueprint $table): void {
            $table->string('origin_country', 2)->nullable();
            $table->string('origin_postcode', 12)->nullable();
            $table->string('destination_country', 2)->nullable();
            $table->string('destination_postcode', 12)->nullable();
            $table->decimal('loading_meters', 8, 2)->nullable();
            $table->json('surcharge_types')->nullable();
        });
    }

    private function invoiceLines(): void
    {
        if (! Schema::hasTable('tms_freight_invoice_lines') || Schema::hasColumn('tms_freight_invoice_lines', 'billed_weight_kg')) {
            return;
        }

        Schema::table('tms_freight_invoice_lines', function (Blueprint $table): void {
            $table->decimal('billed_weight_kg', 12, 3)->nullable();
            $table->decimal('expected_weight_kg', 12, 3)->nullable();
            $table->decimal('chargeable_weight_kg', 12, 3)->nullable();
            $table->decimal('weight_variance_kg', 12, 3)->nullable();
            $table->string('weight_finding', 20)->nullable();
            $table->uuid('purchase_order_id')->nullable()->index();
            $table->string('delivery_note_reference', 60)->nullable();
        });
    }

    private function surcharges(): void
    {
        if (Schema::hasTable('tms_tariff_surcharges')) {
            return;
        }

        Schema::create('tms_tariff_surcharges', function (Blueprint $table): void {
            $table->uuid('id')->primary();
            $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
            $table->foreignUuid('carrier_id')->constrained('tms_carriers')->cascadeOnDelete();
            $table->foreignUuid('tariff_table_id')->nullable()->constrained('tms_tariff_tables')->cascadeOnDelete();
            $table->string('surcharge_type', 20);
            $table->string('calc_mode', 10)->default('fixed');
            $table->decimal('value', 14, 4)->default('0');
            $table->string('label', 120)->nullable();
            $table->boolean('is_active')->default(true);
            $table->timestamps();
            $table->softDeletes();

            $table->index(['tenant_id', 'carrier_id', 'is_active'], 'tms_surcharge_carrier_ix');
        });
    }

    private function zones(): void
    {
        if (! Schema::hasTable('tms_zones')) {
            Schema::create('tms_zones', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->string('country', 2);
                $table->string('code', 30);
                $table->string('name', 120);
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'country', 'code'], 'tms_zone_code_ix');
            });
        }

        if (! Schema::hasTable('tms_zone_prefixes')) {
            Schema::create('tms_zone_prefixes', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->foreignUuid('tenant_id')->nullable()->constrained('tenants')->cascadeOnDelete();
                $table->foreignUuid('zone_id')->constrained('tms_zones')->cascadeOnDelete();
                $table->string('country', 2);
                $table->string('postcode_prefix', 12);
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'country', 'postcode_prefix'], 'tms_zone_prefix_ix');
            });
        }
    }
};
