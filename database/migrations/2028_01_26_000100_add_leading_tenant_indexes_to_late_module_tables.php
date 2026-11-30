<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

return new class extends Migration
{
    /**
     * Tables of recent modules whose tenant_id had no index with tenant_id as leading column
     * (the architecture tests require one on every tenant scoped table).
     *
     * @var list<string>
     */
    private const TABLES = [
        'bia_measurements',
        'ic_consolidation_packages',
        'ic_manual_adjustments',
        'ic_netting_items',
        'ic_netting_runs',
        'ic_party_links',
        'ic_reconciliation_batches',
        'ic_reconciliation_items',
        'ic_run_workflow_events',
        'ic_sync_events',
        'ma_enrollments',
        'ma_journey_steps',
        'ma_metrics',
        'ma_segment_members',
        'ma_step_logs',
        'meal_plan_items',
        'meal_plan_shopping_lists',
        'meal_plans',
        'notary_billing_documents',
        'notary_dossier_assets',
        'notary_dossier_checklist_items',
        'notary_dossier_parties',
        'notary_fee_brackets',
        'product_category_translations',
        'product_translations',
        'shipping_reason_translations',
        'standard_text_translations',
        'unit_of_measure_translations',
        'vat_refund_claim_events',
    ];

    public function up(): void
    {
        foreach (self::TABLES as $table) {
            if (! Schema::hasTable($table) || ! Schema::hasColumn($table, 'tenant_id') || Schema::hasIndex($table, ['tenant_id'])) {
                continue;
            }

            Schema::table($table, static function (Blueprint $blueprint): void {
                $blueprint->index(['tenant_id']);
            });
        }
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            if (Schema::hasTable($table) && Schema::hasIndex($table, ['tenant_id'])) {
                Schema::table($table, static function (Blueprint $blueprint): void {
                    $blueprint->dropIndex(['tenant_id']);
                });
            }
        }
    }
};
