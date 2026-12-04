<?php

declare(strict_types=1);

use Modules\Projects\Enums\ProjectWipMethod;
use Modules\Projects\Enums\WipAccountingStandard;
use Modules\Projects\Services\Wip\ChSwissGaapFer22LongTermContractsStrategy;
use Modules\Projects\Services\Wip\ItOic23LavoriInCorsoSuOrdinazioneArt92_93TuirStrategy;

it('calculates Swiss GAAP FER 22 POC WIP asset and onerous contract loss provision', function (): void {
    $strategy = new ChSwissGaapFer22LongTermContractsStrategy;

    $result = $strategy->calculate([
        'project_id' => '00000000-0000-0000-0000-000000000001',
        'wip_method' => ProjectWipMethod::PocCostToCost,
        'contracted_revenue' => 100000.0,
        'actual_cost' => 60000.0,
        'eac' => 120000.0,
        'billed_to_date' => 40000.0,
        'is_ultra_annual' => true,
        'as_of_date' => '2026-12-31',
    ]);

    expect($result['standard_applied'])->toBe(WipAccountingStandard::ChFer22)
        ->and($result['poc_pct'])->toBe(50.0)
        ->and($result['recognized_revenue'])->toBe(50000.0)
        ->and($result['accrued_wip_asset_amount'])->toBe(10000.0)
        ->and($result['deferred_revenue_liability_amount'])->toBe(0.0)
        ->and($result['onerous_contract_loss_provision_amount'])->toBe(20000.0);
});

it('calculates Italian OIC 23 Art 92 infra-annual at cost and Art 93 ultra-annual Cost-to-Cost POC', function (): void {
    $strategy = new ItOic23LavoriInCorsoSuOrdinazioneArt92_93TuirStrategy;

    $infra = $strategy->calculate([
        'project_id' => '00000000-0000-0000-0000-000000000002',
        'wip_method' => ProjectWipMethod::InfraAnnualCost,
        'contracted_revenue' => 80000.0,
        'actual_cost' => 30000.0,
        'eac' => 60000.0,
        'billed_to_date' => 10000.0,
        'is_ultra_annual' => false,
        'as_of_date' => '2026-12-31',
    ]);

    expect($infra['standard_applied'])->toBe(WipAccountingStandard::ItOic23Art92)
        ->and($infra['recognized_revenue'])->toBe(30000.0)
        ->and($infra['accrued_wip_asset_amount'])->toBe(20000.0);

    $ultra = $strategy->calculate([
        'project_id' => '00000000-0000-0000-0000-000000000003',
        'wip_method' => ProjectWipMethod::PocCostToCost,
        'contracted_revenue' => 200000.0,
        'actual_cost' => 50000.0,
        'eac' => 100000.0,
        'billed_to_date' => 120000.0,
        'is_ultra_annual' => true,
        'as_of_date' => '2026-12-31',
    ]);

    expect($ultra['standard_applied'])->toBe(WipAccountingStandard::ItOic23Art93)
        ->and($ultra['poc_pct'])->toBe(50.0)
        ->and($ultra['recognized_revenue'])->toBe(100000.0)
        ->and($ultra['deferred_revenue_liability_amount'])->toBe(20000.0)
        ->and($ultra['tax_schedule_payload']['document_title'])->toBe('Prospetto Fiscale di Commessa (Modello Redditi)');
});
