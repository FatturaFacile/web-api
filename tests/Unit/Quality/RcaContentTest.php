<?php

declare(strict_types=1);

use Modules\Quality\Models\QmsRcaAnalysis;
use Modules\Quality\Services\NonconformityService;
use Modules\Quality\Support\RcaContent;

it('keeps the 5 whys in order and drops unknown keys', function (): void {
    $content = RcaContent::normalise(QmsRcaAnalysis::FiveWhys, ['whys' => [['answer' => 'a', 'extra' => 'x'], ['question' => 'q?', 'answer' => 'b']], 'noise' => 1]);

    expect($content)->toBe(['whys' => [['question' => null, 'answer' => 'a'], ['question' => 'q?', 'answer' => 'b']]]);
});

it('always returns the six Ishikawa categories in the standard order', function (): void {
    $content = RcaContent::normalise(QmsRcaAnalysis::Ishikawa, ['categories' => ['method' => [['text' => 'No SOP', 'sub_causes' => ['Outdated']]]]]);

    expect(array_keys($content['categories']))->toBe(QmsRcaAnalysis::IshikawaCategories)
        ->and($content['categories']['method'])->toBe([['text' => 'No SOP', 'sub_causes' => ['Outdated']]])
        ->and($content['categories']['man'])->toBe([]);
});

it('builds the eight disciplines with their defaults', function (): void {
    $content = RcaContent::normalise(QmsRcaAnalysis::EightD, ['d2' => ['who' => 'Customer', 'bogus' => 'x'], 'd8' => ['closed' => 1]]);

    expect(array_keys($content))->toBe(QmsRcaAnalysis::Disciplines)
        ->and($content['d2'])->toBe(['who' => 'Customer'])
        ->and($content['d8']['closed'])->toBeTrue()
        ->and($content['d1']['members'])->toBe([])
        ->and($content['d4']['analysis_ids'])->toBe([]);
});

it('has validation rules for each method and none for an unknown one', function (): void {
    expect(RcaContent::rules(QmsRcaAnalysis::FiveWhys))->toHaveKey('content.whys')
        ->and(RcaContent::rules(QmsRcaAnalysis::Ishikawa))->toHaveKey('content.categories')
        ->and(RcaContent::rules(QmsRcaAnalysis::EightD))->toHaveKey('content.d1.members.*.name')
        ->and(RcaContent::rules('fishing'))->toBe([]);
});

it('only allows workflow moves between open statuses and every target is a known status', function (): void {
    $statuses = ['open', 'investigating', 'containment', 'rca_in_progress', 'capa_in_progress', 'verification'];

    foreach (NonconformityService::Transitions as $from => $targets) {
        expect($statuses)->toContain($from);
        foreach ($targets as $target) {
            expect($statuses)->toContain($target)->and($target)->not->toBe($from);
        }
    }

    expect(NonconformityService::Transitions)->not->toHaveKey('closed')->not->toHaveKey('cancelled');
});
