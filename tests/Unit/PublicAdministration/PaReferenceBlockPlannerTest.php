<?php

declare(strict_types=1);

use Modules\PublicAdministration\Domain\Enums\PaReferenceBlock;
use Modules\PublicAdministration\Domain\Services\PaReferenceBlockPlanner;
use Modules\PublicAdministration\Domain\ValueObjects\NsoTriplet;

const PA_PLAN_CIG = 'Z1A2B3C4D5';
const PA_PLAN_CIG_2 = '8123456789';
const PA_PLAN_CUP = 'J12F20000230001';

/**
 * @return array{cig: ?string, cup: ?string, nso_line_id: ?string}
 */
function paPlanLine(?string $cig = null, ?string $cup = null, ?string $nsoLineId = null): array
{
    return ['cig' => $cig, 'cup' => $cup, 'nso_line_id' => $nsoLineId];
}

it('plans a single block without line references when every line shares the header codes', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Contract, 'CONTR-1', '2027-03-01', PA_PLAN_CIG, PA_PLAN_CUP, [paPlanLine(), paPlanLine()]);

    expect($blocks)->toBe([[
        'element' => 'DatiContratto',
        'fields' => [['IdDocumento', 'CONTR-1'], ['Data', '2027-03-01'], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]],
    ]]);
});

it('uses the contract block and the CIG as the document identifier when the invoice states no reference', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(null, null, null, PA_PLAN_CIG, PA_PLAN_CUP, [paPlanLine()]);

    expect($blocks)->toHaveCount(1)
        ->and($blocks[0]['element'])->toBe('DatiContratto')
        ->and($blocks[0]['fields'])->toBe([['IdDocumento', PA_PLAN_CIG], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]]);
});

it('names the element of every reference block', function (PaReferenceBlock $block, string $element): void {
    $blocks = (new PaReferenceBlockPlanner)->plan($block, 'REF-1', null, PA_PLAN_CIG, null, [paPlanLine()]);

    expect($blocks[0]['element'])->toBe($element);
})->with([
    'order' => [PaReferenceBlock::Order, 'DatiOrdineAcquisto'],
    'contract' => [PaReferenceBlock::Contract, 'DatiContratto'],
    'convention' => [PaReferenceBlock::Convention, 'DatiConvenzione'],
    'receipt' => [PaReferenceBlock::Receipt, 'DatiRicezione'],
]);

it('plans one block per CIG when the lines differ, each with its RiferimentoNumeroLinea', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Order, 'ORD-77', '2027-02-10', null, PA_PLAN_CUP, [
        paPlanLine(PA_PLAN_CIG),
        paPlanLine(PA_PLAN_CIG_2),
    ]);

    expect($blocks)->toBe([
        ['element' => 'DatiOrdineAcquisto', 'fields' => [['RiferimentoNumeroLinea', '1'], ['IdDocumento', 'ORD-77'], ['Data', '2027-02-10'], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]]],
        ['element' => 'DatiOrdineAcquisto', 'fields' => [['RiferimentoNumeroLinea', '2'], ['IdDocumento', 'ORD-77'], ['Data', '2027-02-10'], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG_2]]],
    ]);
});

it('groups the lines that share the same codes and falls back to the header codes', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Order, 'ORD-1', null, PA_PLAN_CIG, null, [
        paPlanLine(PA_PLAN_CIG_2),
        paPlanLine(),
        paPlanLine(PA_PLAN_CIG_2),
    ]);

    expect($blocks)->toHaveCount(2)
        ->and($blocks[0]['fields'])->toBe([['RiferimentoNumeroLinea', '1'], ['RiferimentoNumeroLinea', '3'], ['IdDocumento', 'ORD-1'], ['CodiceCIG', PA_PLAN_CIG_2]])
        ->and($blocks[1]['fields'])->toBe([['RiferimentoNumeroLinea', '2'], ['IdDocumento', 'ORD-1'], ['CodiceCIG', PA_PLAN_CIG]]);
});

it('normalises the codes and truncates the reference to the 20 characters of the schema', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Order, str_repeat('A', 30), null, ' z1a2b3c4d5 ', 'j12f20000230001', [paPlanLine()]);

    expect($blocks[0]['fields'])->toBe([['IdDocumento', str_repeat('A', 20)], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]]);
});

it('keeps a block with only the reference when no code is stated', function (): void {
    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Receipt, 'DDT-5', '2027-01-05', null, null, [paPlanLine()]);

    expect($blocks)->toBe([['element' => 'DatiRicezione', 'fields' => [['IdDocumento', 'DDT-5'], ['Data', '2027-01-05']]]]);
});

it('plans nothing when there is neither a reference nor a code', function (): void {
    $planner = new PaReferenceBlockPlanner;

    expect($planner->plan(null, null, null, null, null, [paPlanLine()]))->toBe([])
        ->and($planner->plan(null, null, null, null, null, []))->toBe([]);
});

it('plans one purchase order block per NSO line with the triplet, in the order of the schema type', function (): void {
    $nso = new NsoTriplet('ORD-9001', '2027-01-15', '0201:ABC123');

    $blocks = (new PaReferenceBlockPlanner)->plan(PaReferenceBlock::Receipt, 'IGNORED', '2020-01-01', PA_PLAN_CIG, PA_PLAN_CUP, [
        paPlanLine(null, null, '1'),
        paPlanLine(null, null, '2'),
    ], $nso);

    expect($blocks)->toBe([
        ['element' => 'DatiOrdineAcquisto', 'fields' => [['RiferimentoNumeroLinea', '1'], ['IdDocumento', 'ORD-9001'], ['Data', '2027-01-15'], ['NumItem', '1'], ['CodiceCommessaConvenzione', '#0201:ABC123#'], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]]],
        ['element' => 'DatiOrdineAcquisto', 'fields' => [['RiferimentoNumeroLinea', '2'], ['IdDocumento', 'ORD-9001'], ['Data', '2027-01-15'], ['NumItem', '2'], ['CodiceCommessaConvenzione', '#0201:ABC123#'], ['CodiceCUP', PA_PLAN_CUP], ['CodiceCIG', PA_PLAN_CIG]]],
    ]);
});

it('keeps an NSO block per line even when a single line is billed and uses the commessa of the order', function (): void {
    $nso = new NsoTriplet('ORD-9001', '2027-01-15', '0201:ABC123', 'COM-2027');

    $blocks = (new PaReferenceBlockPlanner)->plan(null, null, null, PA_PLAN_CIG, null, [paPlanLine(null, null, '7')], $nso);

    expect($blocks)->toHaveCount(1)
        ->and($blocks[0]['fields'])->toBe([['RiferimentoNumeroLinea', '1'], ['IdDocumento', 'ORD-9001'], ['Data', '2027-01-15'], ['NumItem', '7'], ['CodiceCommessaConvenzione', '#COM-2027#'], ['CodiceCIG', PA_PLAN_CIG]]);
});

it('omits the NumItem of an invoice line that is not linked to an NSO line', function (): void {
    $nso = new NsoTriplet('ORD-9001', '2027-01-15', null);

    $blocks = (new PaReferenceBlockPlanner)->plan(null, null, null, PA_PLAN_CIG, null, [paPlanLine()], $nso);

    expect($blocks[0]['fields'])->toBe([['RiferimentoNumeroLinea', '1'], ['IdDocumento', 'ORD-9001'], ['Data', '2027-01-15'], ['CodiceCIG', PA_PLAN_CIG]]);
});
