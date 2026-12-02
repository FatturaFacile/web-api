<?php

declare(strict_types=1);

use Illuminate\Database\Migrations\Migration;
use Illuminate\Database\Schema\Blueprint;
use Illuminate\Support\Facades\Schema;

/**
 * Owner policy: every tenant_id column is indexed with tenant_id as leading column (TenantModelCoverageTest).
 * These tables were created with a nullable tenant_id but without that index.
 */
return new class extends Migration
{
    /**
     * @var list<string>
     */
    private const TABLES = [
        'customer_it_asset_links',
        'doctor_fee_settlement_items',
        'environmental_declaration_lines',
        'kit_sterilization_cycles',
        'msp_reconciliation_findings',
        'msp_renewal_proposals',
        'msp_sla_credits',
        'nso_order_events',
        'nso_order_lines',
        'pagopa_iuv_sequences',
        'qms_nonconformity_events',
        'sla_policy_tiers',
        'tax_engine_oss_return_lines',
        'tax_engine_oss_xml_files',
        'tax_engine_rule_translations',
        'tax_engine_vat_code_translations',
        'tax_engine_vat_rate_intervals',
        'tpc_ch_authority_rules',
        'tpc_f24_lines',
        'tpc_legal_interest_rates',
        'tpc_pain001_exports',
        'tpc_ravvedimento_calculations',
        'tpc_ravvedimento_tiers',
        'tpc_swiss_installments',
        'tpc_tax_codes',
    ];

    public function up(): void
    {
        foreach (self::TABLES as $table) {
            if (! Schema::hasTable($table) || ! Schema::hasColumn($table, 'tenant_id') || $this->hasLeadingTenantIndex($table)) {
                continue;
            }

            Schema::table($table, function (Blueprint $blueprint) use ($table): void {
                $blueprint->index('tenant_id', $table.'_tenant_id_index');
            });
        }
    }

    public function down(): void
    {
        foreach (self::TABLES as $table) {
            if (Schema::hasTable($table) && Schema::hasIndex($table, $table.'_tenant_id_index')) {
                Schema::table($table, function (Blueprint $blueprint) use ($table): void {
                    $blueprint->dropIndex($table.'_tenant_id_index');
                });
            }
        }
    }

    private function hasLeadingTenantIndex(string $table): bool
    {
        foreach (Schema::getIndexes($table) as $index) {
            if (($index['columns'][0] ?? null) === 'tenant_id') {
                return true;
            }
        }

        return false;
    }
};
