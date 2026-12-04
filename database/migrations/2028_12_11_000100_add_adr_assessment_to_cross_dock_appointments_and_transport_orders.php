<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Mod 236 — ADR assessment of the loads of the logistics documents (issue #482): the dangerous goods flag, the ADR points total, the blocked flag and the
 * snapshot (incompatible pairs, warnings) of the cross-dock orders, the dock appointments and the transport orders. The appointments and the transport
 * orders also keep the declared dangerous goods items (product and quantity) the assessment is computed from. Dialect-agnostic.
 */
return new class extends Migration
{
    /**
     * @var array<string, bool> table => keeps the declared items
     */
    private const array TABLES = ['wms_cross_dock_orders' => false, 'dock_appointments' => true, 'tms_transport_orders' => true];

    public function up(): void
    {
        foreach (self::TABLES as $table => $withItems) {
            if (! Schema::hasTable($table) || Schema::hasColumn($table, 'adr_has_dangerous_goods')) {
                continue;
            }

            Schema::table($table, function (Blueprint $blueprint) use ($withItems): void {
                $blueprint->boolean('adr_has_dangerous_goods')->default(false);
                $blueprint->decimal('adr_total_points', 12, 2)->default(0);
                $blueprint->boolean('adr_requires_full_adr')->default(false);
                $blueprint->boolean('adr_blocked')->default(false);
                $blueprint->json('adr_assessment')->nullable();
                $blueprint->timestamp('adr_checked_at')->nullable();

                if ($withItems) {
                    $blueprint->json('adr_items')->nullable();
                }
            });
        }
    }

    public function down(): void
    {
        foreach (self::TABLES as $table => $withItems) {
            if (! Schema::hasTable($table) || ! Schema::hasColumn($table, 'adr_has_dangerous_goods')) {
                continue;
            }

            Schema::table($table, function (Blueprint $blueprint) use ($withItems): void {
                $blueprint->dropColumn(['adr_has_dangerous_goods', 'adr_total_points', 'adr_requires_full_adr', 'adr_blocked', 'adr_assessment', 'adr_checked_at']);

                if ($withItems) {
                    $blueprint->dropColumn('adr_items');
                }
            });
        }
    }
};
