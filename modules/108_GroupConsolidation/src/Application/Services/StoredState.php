<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Application\Services;

use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Enums\PerimeterStatus;
use Modules\GroupConsolidation\Domain\Exceptions\GroupConsolidationException;
use Modules\GroupConsolidation\Models\ConsCurrencyTranslationRun;
use Modules\GroupConsolidation\Models\ConsEliminationJournal;
use Modules\GroupConsolidation\Models\ConsPerimeter;

/**
 * The results a run stored for a perimeter, read back as domain objects.
 */
final class StoredState
{
    /**
     * A perimeter whose inputs changed after the last run has no valid results.
     */
    public function assertExecuted(ConsPerimeter $perimeter): void
    {
        if ($perimeter->status === PerimeterStatus::Draft) {
            throw GroupConsolidationException::conflict('consolidation_not_executed');
        }
    }

    /**
     * @return array<string, TranslationResult>
     */
    public function translations(ConsPerimeter $perimeter): array
    {
        $result = [];

        foreach (ConsCurrencyTranslationRun::query()->where('perimeter_id', $perimeter->id)->get() as $run) {
            $result[(string) $run->node_id] = new TranslationResult(
                (string) $run->node_id,
                $run->local_currency,
                $run->presentation_currency,
                new Rates(
                    bcadd((string) $run->closing_rate, '0', 8),
                    bcadd((string) $run->average_rate, '0', 8),
                    bcadd((string) $run->historical_rate, '0', 8),
                    $run->opening_rate !== null ? bcadd((string) $run->opening_rate, '0', 8) : null,
                ),
                array_map(static fn (array $row): TranslatedLine => TranslatedLine::fromArray($row), $run->lines),
                array_map(static fn (array $row): TranslatedLine => TranslatedLine::fromArray($row), $run->opening_lines ?? []),
                (string) $run->assets_translated,
                (string) $run->liabilities_translated,
                (string) $run->equity_translated,
                (string) $run->net_income_translated,
                (string) $run->net_assets_closing,
                (string) $run->cta,
            );
        }

        return $result;
    }

    /**
     * Journals with their lines.
     *
     * @return \Illuminate\Database\Eloquent\Collection<int, ConsEliminationJournal>
     */
    public function journals(ConsPerimeter $perimeter, ?string $phase = null): \Illuminate\Database\Eloquent\Collection
    {
        return ConsEliminationJournal::query()
            ->where('perimeter_id', $perimeter->id)
            ->when($phase !== null && $phase !== '', static fn ($query) => $query->where('phase', $phase))
            ->with('lines')
            ->orderBy('is_automatic', 'desc')
            ->orderBy('number')
            ->get();
    }
}
