<?php

declare(strict_types=1);

use Modules\SupplierPortal\Enums\AsnStatus;
use Modules\SupplierPortal\Enums\LogisticUnitType;
use Modules\SupplierPortal\Enums\OrderAttachmentKind;
use Modules\SupplierPortal\Enums\ProposalStatus;
use Modules\SupplierPortal\Exceptions\OrderCollaborationException;
use Modules\SupplierPortal\Support\ProposalVariance;

it('computes the percent variance in exact decimals', function (string $original, string $proposed, ?string $expected): void {
    expect(ProposalVariance::percent($original, $proposed))->toBe($expected);
})->with([
    'increase' => ['100', '110', '10.0000'],
    'decrease' => ['100', '90', '-10.0000'],
    'no change' => ['2.5000', '2.5000', '0.0000'],
    'thirds are rounded to four decimals' => ['3', '4', '33.3333'],
    'small price step' => ['2.5000', '2.7500', '10.0000'],
    'four decimal prices' => ['0.0003', '0.0004', '33.3333'],
    'half away from zero' => ['8', '9', '12.5000'],
    'negative rounding' => ['3', '2', '-33.3333'],
    'doubling' => ['0.5', '1', '100.0000'],
    'original zero has no percent' => ['0', '5', null],
    'original zero decimal has no percent' => ['0.0000', '5', null],
]);

it('computes the date shift in days', function (?string $original, ?string $proposed, ?int $expected): void {
    expect(ProposalVariance::days($original, $proposed))->toBe($expected);
})->with([
    'later' => ['2027-07-01', '2027-07-20', 19],
    'earlier' => ['2027-07-20', '2027-07-01', -19],
    'same day' => ['2027-07-01', '2027-07-01', 0],
    'across a month end' => ['2027-01-31', '2027-02-01', 1],
    'across a leap day' => ['2028-02-28', '2028-03-01', 2],
    'no original date' => [null, '2027-07-01', null],
    'no proposed date' => ['2027-07-01', null, null],
]);

it('lets a shipping notice move only along the allowed transitions', function (): void {
    expect(AsnStatus::Draft->canTransitionTo(AsnStatus::Submitted))->toBeTrue()
        ->and(AsnStatus::Draft->canTransitionTo(AsnStatus::Cancelled))->toBeTrue()
        ->and(AsnStatus::Draft->canTransitionTo(AsnStatus::Received))->toBeFalse()
        ->and(AsnStatus::Submitted->canTransitionTo(AsnStatus::Receiving))->toBeTrue()
        ->and(AsnStatus::Submitted->canTransitionTo(AsnStatus::Received))->toBeTrue()
        ->and(AsnStatus::Submitted->canTransitionTo(AsnStatus::Cancelled))->toBeTrue()
        ->and(AsnStatus::Submitted->canTransitionTo(AsnStatus::Draft))->toBeFalse()
        ->and(AsnStatus::Receiving->canTransitionTo(AsnStatus::Received))->toBeTrue()
        ->and(AsnStatus::Receiving->canTransitionTo(AsnStatus::Cancelled))->toBeFalse()
        ->and(AsnStatus::Received->transitions())->toBe([])
        ->and(AsnStatus::Cancelled->transitions())->toBe([]);
});

it('only lets the supplier edit a draft and counts submitted and receiving notices as goods on the way', function (): void {
    expect(AsnStatus::Draft->isEditable())->toBeTrue()
        ->and(AsnStatus::Submitted->isEditable())->toBeFalse()
        ->and(AsnStatus::inTransit())->toBe([AsnStatus::Submitted, AsnStatus::Receiving]);
});

it('keeps the status vocabularies the API documents', function (): void {
    expect(AsnStatus::values())->toBe(['DRAFT', 'SUBMITTED', 'RECEIVING', 'RECEIVED', 'CANCELLED'])
        ->and(ProposalStatus::values())->toBe(['PENDING', 'APPROVED', 'REJECTED', 'WITHDRAWN'])
        ->and(LogisticUnitType::values())->toBe(['pallet', 'box'])
        ->and(OrderAttachmentKind::values())->toBe(['drawing', 'specification', 'certificate', 'other'])
        ->and(ProposalStatus::Pending->isOpen())->toBeTrue()
        ->and(ProposalStatus::Approved->isOpen())->toBeFalse();
});

it('translates the message of a rule violation in the language of the request and keeps a stable code', function (string $locale, string $expected): void {
    app()->setLocale($locale);

    $exception = OrderCollaborationException::because('asn_quantity_exceeds_open', ['line' => 2, 'quantity' => '120.0000', 'allowed' => '100.0000']);

    expect($exception->getMessage())->toBe($expected)
        ->and($exception->errorCode)->toBe('asn_quantity_exceeds_open')
        ->and($exception->params)->toBe(['line' => 2, 'quantity' => '120.0000', 'allowed' => '100.0000']);

    $body = $exception->render()->getData(true);
    expect($body['code'])->toBe('ASN_QUANTITY_EXCEEDS_OPEN')->and($body['status'])->toBe(422)->and($body['detail'])->toBe($expected)->and($body['params'])->toBe(['line' => 2, 'quantity' => '120.0000', 'allowed' => '100.0000']);
})->with([
    'english' => ['en', 'Order line 2: the shipped quantity 120.0000 exceeds the quantity still open (100.0000).'],
    'italian' => ['it', 'Riga d’ordine 2: la quantità spedita 120.0000 supera la quantità ancora aperta (100.0000).'],
    'german' => ['de', 'Bestellposition 2: Die versendete Menge 120.0000 übersteigt die noch offene Menge (100.0000).'],
    'french' => ['fr', 'Ligne de commande 2 : la quantité expédiée 120.0000 dépasse la quantité encore ouverte (100.0000).'],
]);

it('answers 404 for a notice code that matches nothing', function (): void {
    $exception = OrderCollaborationException::because('asn_not_found', [], 404);

    expect($exception->render()->getStatusCode())->toBe(404)->and($exception->render()->getData(true)['code'])->toBe('ASN_NOT_FOUND');
});
