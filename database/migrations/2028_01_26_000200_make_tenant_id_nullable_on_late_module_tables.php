<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const TABLES = [
        'aeo_compliance_audits',
        'customs_bonded_mrn_lots',
        'customs_cgu_guarantee_ledger',
        'customs_discharge_movements',
        'customs_warehouse_authorizations',
        'ma_attributions',
        'ma_campaigns',
        'ma_consent_events',
        'ma_consents',
        'ma_enrollments',
        'ma_journey_steps',
        'ma_messages',
        'ma_metrics',
        'ma_segment_members',
        'ma_segments',
        'ma_step_logs',
        'ma_suppressions',
        'mill_byproduct_movements',
        'mill_deliveries',
        'mill_milling_cycles',
        'mill_settlements',
        'mill_sian_movements',
        'mill_tanks',
        'stock_traceability_links',
        'vat_depot_50bis_registers',
    ];

    /**
     * The tenant policy is a nullable tenant_id on every table; these tables were created with NOT NULL.
     */
    public function up(): void
    {
        foreach (self::TABLES as $tableName) {
            if (! Schema::hasTable($tableName) || ! Schema::hasColumn($tableName, 'tenant_id')) {
                continue;
            }

            Schema::table($tableName, function (Blueprint $table): void {
                $table->uuid('tenant_id')->nullable()->change();
            });
        }
    }

    public function down(): void
    {
        // Nullable is the policy; reverting would fail on generic rows.
    }
};
