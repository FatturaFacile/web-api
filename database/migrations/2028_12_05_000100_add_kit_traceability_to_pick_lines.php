<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Epic #153: a phantom kit is picked as its components. Every component line of a pick list or of a wave picking
 * task keeps the kit product it was exploded from, so the kit line of the order stays traceable on the floor.
 */
return new class extends Migration
{
    public function up(): void
    {
        foreach (['stock_pick_lines', 'picking_task_lines'] as $table) {
            if (Schema::hasTable($table) && ! Schema::hasColumn($table, 'kit_product_id')) {
                Schema::table($table, function (Blueprint $blueprint): void {
                    $blueprint->uuid('kit_product_id')->nullable();
                });
            }
        }
    }

    public function down(): void
    {
        foreach (['stock_pick_lines', 'picking_task_lines'] as $table) {
            if (Schema::hasTable($table) && Schema::hasColumn($table, 'kit_product_id')) {
                Schema::table($table, function (Blueprint $blueprint): void {
                    $blueprint->dropColumn('kit_product_id');
                });
            }
        }
    }
};
