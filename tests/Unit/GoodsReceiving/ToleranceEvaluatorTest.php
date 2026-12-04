<?php

declare(strict_types=1);

use Modules\GoodsReceiving\Enums\EnforcementMode;
use Modules\GoodsReceiving\Enums\ToleranceStatus;
use Modules\GoodsReceiving\Services\ToleranceEvaluator;
use Modules\GoodsReceiving\Services\TrackingValidator;
use Modules\Inventory\Models\StockItem;

test('a delivery inside the over tolerance is within tolerance', function (): void {
    $result = ToleranceEvaluator::evaluate('100', '0', '105', '0', '5', '0', EnforcementMode::BlockRequireBuyerApproval, false);

    expect($result['status'])->toBe(ToleranceStatus::WithinTolerance)->and($result['variance_pct'])->toBe('5.0000');
});

test('an over delivery warns in warn mode and blocks in buyer approval mode', function (): void {
    $warn = ToleranceEvaluator::evaluate('100', '0', '110', '0', '5', '0', EnforcementMode::Warn, false);
    $block = ToleranceEvaluator::evaluate('100', '0', '110', '0', '5', '0', EnforcementMode::BlockRequireBuyerApproval, false);

    expect($warn['status'])->toBe(ToleranceStatus::OverToleranceWarning)
        ->and($block['status'])->toBe(ToleranceStatus::OverToleranceBlocked)
        ->and($block['variance_pct'])->toBe('10.0000');
});

test('the tolerance counts what was received before and ignores the rejected quantity', function (): void {
    // 60 already received, 50 delivered of which 10 rejected: 100 accepted in total, exactly the ordered quantity.
    $exact = ToleranceEvaluator::evaluate('100', '60', '50', '10', '0', '0', EnforcementMode::BlockRequireBuyerApproval, false);
    $over = ToleranceEvaluator::evaluate('100', '60', '50', '0', '0', '0', EnforcementMode::BlockRequireBuyerApproval, false);

    expect($exact['status'])->toBe(ToleranceStatus::WithinTolerance)->and($exact['variance_pct'])->toBe('0.0000')
        ->and($over['status'])->toBe(ToleranceStatus::OverToleranceBlocked)->and($over['variance_pct'])->toBe('10.0000');
});

test('a short delivery counts only when it is final', function (): void {
    $partial = ToleranceEvaluator::evaluate('100', '0', '80', '0', '0', '5', EnforcementMode::BlockRequireBuyerApproval, false);
    $final = ToleranceEvaluator::evaluate('100', '0', '80', '0', '0', '5', EnforcementMode::BlockRequireBuyerApproval, true);
    $finalWarn = ToleranceEvaluator::evaluate('100', '0', '80', '0', '0', '5', EnforcementMode::Warn, true);
    $finalInside = ToleranceEvaluator::evaluate('100', '0', '96', '0', '0', '5', EnforcementMode::BlockRequireBuyerApproval, true);

    expect($partial['status'])->toBe(ToleranceStatus::WithinTolerance)
        ->and($final['status'])->toBe(ToleranceStatus::UnderToleranceBlocked)->and($final['variance_pct'])->toBe('-20.0000')
        ->and($finalWarn['status'])->toBe(ToleranceStatus::UnderToleranceWarning)
        ->and($finalInside['status'])->toBe(ToleranceStatus::WithinTolerance);
});

test('a buyer authorisation turns a blocked line into an approved override and leaves the rest alone', function (): void {
    $overridden = ToleranceEvaluator::evaluate('100', '0', '120', '0', '5', '0', EnforcementMode::BlockRequireBuyerApproval, false, true);
    $untouched = ToleranceEvaluator::evaluate('100', '0', '103', '0', '5', '0', EnforcementMode::BlockRequireBuyerApproval, false, true);
    $warning = ToleranceEvaluator::evaluate('100', '0', '120', '0', '5', '0', EnforcementMode::Warn, false, true);

    expect($overridden['status'])->toBe(ToleranceStatus::ApprovedOverride)
        ->and($untouched['status'])->toBe(ToleranceStatus::WithinTolerance)
        ->and($warning['status'])->toBe(ToleranceStatus::OverToleranceWarning);
});

test('an order line without quantity never divides by zero', function (): void {
    $result = ToleranceEvaluator::evaluate('0', '0', '5', '0', '0', '0', EnforcementMode::Warn, false);

    expect($result['variance_pct'])->toBe('0.0000')->and($result['status'])->toBe(ToleranceStatus::WithinTolerance);
});

test('the tracking requirements follow the tracking type and the shelf life of the item', function (): void {
    $lot = new StockItem(['tracking_type' => 'lot']);
    $serial = new StockItem(['tracking_type' => 'serial', 'shelf_life_days' => 30]);
    $plain = new StockItem(['tracking_type' => 'none']);

    expect(TrackingValidator::requirements($lot))->toBe(['lot_required' => true, 'serial_required' => false, 'expiry_required' => false])
        ->and(TrackingValidator::requirements($serial))->toBe(['lot_required' => false, 'serial_required' => true, 'expiry_required' => true])
        ->and(TrackingValidator::requirements($plain))->toBe(['lot_required' => false, 'serial_required' => false, 'expiry_required' => false])
        ->and(TrackingValidator::requirements(null))->toBe(['lot_required' => false, 'serial_required' => false, 'expiry_required' => false]);
});
