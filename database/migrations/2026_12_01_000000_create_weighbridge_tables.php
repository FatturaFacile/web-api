<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Database\Schema\ColumnDefinition;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Single definition of the weighbridge schema shared by Inventory (vehicle cards, two-pass delivery weighing) and
     * ScrapMetalTrading (scrap intake tickets). Safe on databases that already ran either of the two earlier
     * migrations: missing objects are created, an existing ticket table is widened in place and no data is dropped.
     */
    public function up(): void
    {
        $this->createVehiclesAndReadings();

        if (Schema::hasTable('weighbridge_tickets')) {
            $this->upgradeTickets();
        } else {
            Schema::create('weighbridge_tickets', function (Blueprint $table): void {
                $table->uuid('id')->primary();

                foreach ($this->ticketColumns() as $column) {
                    $column($table);
                }

                $table->timestamps();
                $table->softDeletes();
                $table->unique(['tenant_id', 'ticket_number'], 'uq_weighbridge_ticket_number');
                $this->addForeignKey($table, 'weighbridge_vehicle_id');
                $this->addForeignKey($table, 'delivery_note_item_id');

                foreach ($this->indexedColumns() as $name) {
                    $table->index($name);
                }
            });
        }

        $this->extendDeliveryNoteItems();
    }

    public function down(): void
    {
        Schema::table('delivery_note_items', function (Blueprint $table): void {
            $table->dropColumn(['uom', 'weighbridge_ticket_id']);
        });

        Schema::dropIfExists('weighbridge_tickets');
        Schema::dropIfExists('weighbridge_readings');
        Schema::dropIfExists('weighbridge_vehicles');
    }

    private function createVehiclesAndReadings(): void
    {
        if (! Schema::hasTable('weighbridge_vehicles')) {
            Schema::create('weighbridge_vehicles', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->string('license_plate', 30);
                $table->string('card_number', 50)->nullable();
                $table->uuid('contact_id')->nullable()->index();
                $table->decimal('stored_tare_kg', 12, 3)->nullable();
                $table->date('tare_recorded_on')->nullable();
                $table->text('notes')->nullable();
                $table->boolean('is_active')->default(true);
                $table->timestamps();
                $table->softDeletes();

                $table->foreign('contact_id')->references('id')->on('contacts')->nullOnDelete();
                $table->unique(['tenant_id', 'license_plate'], 'uq_weighbridge_vehicle_plate');
            });
        }

        if (! Schema::hasTable('weighbridge_readings')) {
            Schema::create('weighbridge_readings', function (Blueprint $table): void {
                $table->uuid('id')->primary();
                $table->uuid('tenant_id')->index();
                $table->string('device_code', 50);
                $table->decimal('weight_kg', 12, 3);
                $table->boolean('is_stable')->default(true);
                $table->timestamp('read_at');
                $table->timestamps();
                $table->softDeletes();

                $table->index(['tenant_id', 'device_code', 'read_at'], 'idx_weighbridge_reading_device');
            });
        }
    }

    /**
     * Columns filled by only one of the two modules are nullable or have a default.
     *
     * @return array<string, Closure(Blueprint): ColumnDefinition>
     */
    private function ticketColumns(): array
    {
        return [
            'tenant_id' => fn (Blueprint $t) => $t->uuid('tenant_id'),
            'ticket_number' => fn (Blueprint $t) => $t->string('ticket_number', 64),
            'direction' => fn (Blueprint $t) => $t->string('direction', 16)->default('outbound'),
            'status' => fn (Blueprint $t) => $t->string('status', 24)->default('open'),

            // Inventory
            'weighbridge_vehicle_id' => fn (Blueprint $t) => $t->uuid('weighbridge_vehicle_id')->nullable(),
            'contact_id' => fn (Blueprint $t) => $t->uuid('contact_id')->nullable(),
            'stock_item_id' => fn (Blueprint $t) => $t->uuid('stock_item_id')->nullable(),
            'first_weight_kg' => fn (Blueprint $t) => $t->decimal('first_weight_kg', 12, 3)->nullable(),
            'second_weight_kg' => fn (Blueprint $t) => $t->decimal('second_weight_kg', 12, 3)->nullable(),
            'used_stored_tare' => fn (Blueprint $t) => $t->boolean('used_stored_tare')->default(false),
            'delivery_note_item_id' => fn (Blueprint $t) => $t->uuid('delivery_note_item_id')->nullable(),
            'billing_uom' => fn (Blueprint $t) => $t->string('billing_uom', 5)->nullable(),
            'density_kg_m3' => fn (Blueprint $t) => $t->decimal('density_kg_m3', 12, 3)->nullable(),
            'billed_quantity' => fn (Blueprint $t) => $t->decimal('billed_quantity', 14, 4)->nullable(),
            'created_by' => fn (Blueprint $t) => $t->uuid('created_by')->nullable(),

            // Shared weighing values
            'first_weighed_at' => fn (Blueprint $t) => $t->timestamp('first_weighed_at')->nullable(),
            'second_weighed_at' => fn (Blueprint $t) => $t->timestamp('second_weighed_at')->nullable(),
            'gross_kg' => fn (Blueprint $t) => $t->decimal('gross_kg', 12, 3)->nullable(),
            'tare_kg' => fn (Blueprint $t) => $t->decimal('tare_kg', 12, 3)->nullable(),
            'net_kg' => fn (Blueprint $t) => $t->decimal('net_kg', 12, 3)->nullable(),

            // ScrapMetalTrading
            'license_plate' => fn (Blueprint $t) => $t->string('license_plate', 32)->nullable(),
            'driver_name' => fn (Blueprint $t) => $t->string('driver_name')->nullable(),
            'supplier_id' => fn (Blueprint $t) => $t->uuid('supplier_id')->nullable(),
            'supplier_name' => fn (Blueprint $t) => $t->string('supplier_name')->nullable(),
            'is_private_seller' => fn (Blueprint $t) => $t->boolean('is_private_seller')->default(false),
            'payable_net_kg' => fn (Blueprint $t) => $t->decimal('payable_net_kg', 12, 3)->default(0),
            'weigh_mode' => fn (Blueprint $t) => $t->string('weigh_mode', 24)->default('TWO_PASS'),
            'scale_id' => fn (Blueprint $t) => $t->string('scale_id', 64)->nullable(),
            'currency' => fn (Blueprint $t) => $t->string('currency', 3)->default('EUR'),
            'total_amount' => fn (Blueprint $t) => $t->decimal('total_amount', 14, 2)->default(0),
            'invoice_id' => fn (Blueprint $t) => $t->uuid('invoice_id')->nullable(),
            'notes' => fn (Blueprint $t) => $t->text('notes')->nullable(),
        ];
    }

    /**
     * @return list<string>
     */
    private function indexedColumns(): array
    {
        return ['tenant_id', 'status', 'weighbridge_vehicle_id', 'contact_id', 'stock_item_id', 'delivery_note_item_id', 'supplier_id', 'invoice_id'];
    }

    private function upgradeTickets(): void
    {
        foreach (['first_weigh_at' => 'first_weighed_at', 'second_weigh_at' => 'second_weighed_at'] as $old => $new) {
            if (Schema::hasColumn('weighbridge_tickets', $old) && ! Schema::hasColumn('weighbridge_tickets', $new)) {
                Schema::table('weighbridge_tickets', fn (Blueprint $table) => $table->renameColumn($old, $new));
            }
        }

        $existing = Schema::getColumnListing('weighbridge_tickets');

        Schema::table('weighbridge_tickets', function (Blueprint $table) use ($existing): void {
            foreach ($this->ticketColumns() as $name => $column) {
                $definition = $column($table);

                if (in_array($name, $existing, true)) {
                    $definition->change();
                } elseif (in_array($name, ['weighbridge_vehicle_id', 'delivery_note_item_id'], true)) {
                    $this->addForeignKey($table, $name);
                }
            }

            if (! in_array('deleted_at', $existing, true)) {
                $table->softDeletes();
            }
        });

        $missing = array_values(array_filter(
            $this->indexedColumns(),
            static fn (string $name): bool => ! Schema::hasIndex('weighbridge_tickets', [$name]),
        ));

        Schema::table('weighbridge_tickets', function (Blueprint $table) use ($missing): void {
            foreach ($missing as $name) {
                $table->index($name);
            }
        });
    }

    private function addForeignKey(Blueprint $table, string $column): void
    {
        if ($column === 'weighbridge_vehicle_id') {
            $table->foreign($column)->references('id')->on('weighbridge_vehicles')->restrictOnDelete();

            return;
        }

        $table->foreign($column)->references('id')->on('delivery_note_items')->nullOnDelete();
    }

    private function extendDeliveryNoteItems(): void
    {
        $existing = Schema::getColumnListing('delivery_note_items');

        Schema::table('delivery_note_items', function (Blueprint $table) use ($existing): void {
            if (! in_array('uom', $existing, true)) {
                $table->string('uom', 20)->nullable();
            }

            if (! in_array('weighbridge_ticket_id', $existing, true)) {
                $table->uuid('weighbridge_ticket_id')->nullable();
            }
        });
    }
};
