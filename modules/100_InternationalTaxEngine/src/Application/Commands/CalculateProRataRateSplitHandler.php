<?php

declare(strict_types=1);

namespace Modules\InternationalTaxEngine\Application\Commands;

use Modules\InternationalTaxEngine\Application\Services\TaxEngineDictionary;
use Modules\InternationalTaxEngine\Domain\Contracts\VatRateCatalog;
use Modules\InternationalTaxEngine\Domain\Exceptions\TaxEngineException;
use Modules\InternationalTaxEngine\Domain\Services\ProRataSplitCalculator;

/**
 * Allocates an amount across the rate intervals of a code in a period. It is the same calculator the determination uses; this command exposes it to the
 * split wizard, which previews the cut-off dates, the day counts, the old and new VAT and the rounding before the user confirms.
 */
final readonly class CalculateProRataRateSplitHandler
{
    public function __construct(private VatRateCatalog $catalog, private ProRataSplitCalculator $calculator, private TaxEngineDictionary $dictionary) {}

    /**
     * @return array<string, mixed>
     */
    public function handle(CalculateProRataRateSplitCommand $command): array
    {
        $code = $this->catalog->codeByCode($command->vatCode) ?? throw TaxEngineException::because('vat_code_not_found', ['code' => $command->vatCode], 404);
        $intervals = $this->catalog->intervalsOverlapping($code, $command->periodStart, $command->periodEnd);
        $result = $this->calculator->split($intervals, $command->periodStart, $command->periodEnd, $command->netAmount, $command->currency, $command->method);

        return [
            'vat_code' => ['code' => $code->code, 'name' => $code->name($this->dictionary->language($command->locale)), 'country' => $code->country, 'tax_category' => $code->category->value],
            'period_start' => $command->periodStart->toDateString(),
            'period_end' => $command->periodEnd->toDateString(),
            'currency' => strtoupper($command->currency),
            'total_days' => (int) $command->periodStart->diff($command->periodEnd)->days + 1,
            'intervals' => array_map(static fn ($interval): array => $interval->toArray(), $intervals),
        ] + $result->toArray();
    }
}
