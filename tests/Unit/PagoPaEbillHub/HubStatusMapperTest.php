<?php

declare(strict_types=1);

use Illuminate\Support\Carbon;
use Modules\PagoPaEbillHub\Domain\Enums\HubTransmissionStatus;
use Modules\PagoPaEbillHub\Domain\Services\HubStatusMapper;
use Modules\SwissEbill\Domain\Enums\EbillTransmissionStatus;
use Modules\SwissEbill\Models\EbillTransmission;

function hubTransmission(EbillTransmissionStatus $status, array $attributes = []): EbillTransmission
{
    return (new EbillTransmission)->forceFill(['status' => $status] + $attributes);
}

it('derives the lifecycle badge of the monitor from the state machine of the eBill', function (EbillTransmissionStatus $status, HubTransmissionStatus $badge): void {
    expect(HubStatusMapper::of(hubTransmission($status)))->toBe($badge);
})->with([
    [EbillTransmissionStatus::Draft, HubTransmissionStatus::Queued],
    [EbillTransmissionStatus::Queued, HubTransmissionStatus::Queued],
    [EbillTransmissionStatus::Transmitted, HubTransmissionStatus::Submitted],
    [EbillTransmissionStatus::DeliveredToEbanking, HubTransmissionStatus::DeliveredToEbanking],
    [EbillTransmissionStatus::ApprovedByDebtor, HubTransmissionStatus::ApprovedForPayment],
    [EbillTransmissionStatus::PaidReconciled, HubTransmissionStatus::Paid],
    [EbillTransmissionStatus::RejectedByDebtor, HubTransmissionStatus::Rejected],
    [EbillTransmissionStatus::FailedTechnical, HubTransmissionStatus::Rejected],
]);

it('shows a delivered eBill as viewed once the debtor opened it', function (): void {
    $viewed = hubTransmission(EbillTransmissionStatus::DeliveredToEbanking, ['viewed_at' => Carbon::parse('2028-01-01 10:00:00')]);

    expect(HubStatusMapper::of($viewed))->toBe(HubTransmissionStatus::Viewed);
});

it('shows the fallback whatever the network status was', function (EbillTransmissionStatus $status): void {
    $transmission = hubTransmission($status, ['fallback_executed_at' => Carbon::parse('2028-01-01 10:00:00')]);

    expect(HubStatusMapper::of($transmission))->toBe(HubTransmissionStatus::FallbackTriggered);
})->with([EbillTransmissionStatus::Cancelled, EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Transmitted]);
