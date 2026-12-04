<?php

declare(strict_types=1);

use Modules\PrintDesigner\Domain\Services\Render\PaginationSpec;
use Modules\PrintDesigner\Domain\Services\Render\TablePaginator;

function paginatorSpec(float $lastLimit = 192.0, float $carry = 7.0): PaginationSpec
{
    return new PaginationSpec(88, 44, 285, $lastLimit, 7, true, $carry, 31);
}

test('a short table stays on one page', function (): void {
    $pages = (new TablePaginator)->paginate(array_fill(0, 4, 6.0), paginatorSpec());

    expect($pages)->toHaveCount(1)
        ->and($pages[0]['is_last'])->toBeTrue()
        ->and($pages[0]['carried_forward'])->toBeFalse()
        ->and($pages[0]['brought_forward'])->toBeFalse()
        ->and($pages[0]['rows'])->toBe([0, 1, 2, 3]);
});

test('a long table flows over pages with a carry-forward row between them', function (): void {
    $pages = (new TablePaginator)->paginate(array_fill(0, 120, 6.0), paginatorSpec());
    $last = $pages[array_key_last($pages)];

    expect(count($pages))->toBeGreaterThan(1)
        ->and($pages[0]['carried_forward'])->toBeTrue()
        ->and($pages[1]['brought_forward'])->toBeTrue()
        ->and($last['is_last'])->toBeTrue()
        ->and($last['carried_forward'])->toBeFalse()
        ->and(array_merge(...array_column($pages, 'rows')))->toBe(range(0, 119));
});

test('the last page keeps the Swiss payment part area free', function (): void {
    $withBill = (new TablePaginator)->paginate(array_fill(0, 12, 6.0), paginatorSpec(192.0));
    $without = (new TablePaginator)->paginate(array_fill(0, 12, 6.0), paginatorSpec(285.0));
    $last = $withBill[array_key_last($withBill)];

    expect(count($withBill))->toBeGreaterThanOrEqual(count($without))
        ->and($last['rows_bottom'])->toBeLessThanOrEqual(192.0 + 0.01);
});

test('carry-forward is disabled with a zero height', function (): void {
    $pages = (new TablePaginator)->paginate(array_fill(0, 120, 6.0), paginatorSpec(285.0, 0.0));

    expect(array_filter($pages, static fn (array $page): bool => $page['carried_forward'] || $page['brought_forward']))->toBe([]);
});

test('an empty table still produces one page', function (): void {
    $pages = (new TablePaginator)->paginate([], paginatorSpec());

    expect($pages)->toHaveCount(1)->and($pages[0]['rows'])->toBe([]);
});
