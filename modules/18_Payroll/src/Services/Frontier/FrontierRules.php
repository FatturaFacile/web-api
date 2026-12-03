<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

use Modules\Payroll\Services\LegalParameterSet;

/**
 * The rules of the Switzerland-Italy agreement of 23 December 2020 (in force 17 July 2023, applied from 1 January 2024,
 * Italian Law 13 June 2023 n. 83) and of the teleworking protocol, as parameters of a year. The statutory figures have
 * defaults; a company or generic row of the legal topics `frontier_italy` and `frontier_tax_it` overrides them.
 */
final readonly class FrontierRules
{
    /** Euro of income exempt in Italy for the new frontier workers. */
    public const string DefaultFranchigiaEur = '10000';

    /** Share of the Swiss withholding tax the new regime keeps at 80 %. */
    public const string DefaultSwissSharePercent = '80';

    /**
     * @param  list<string>  $borderCantons
     * @param  list<string>  $oldRegimeTariffs
     * @param  list<string>  $newRegimeTariffs
     * @param  list<array{upto: string|null, rate: string}>  $irpefBrackets  Ascending; the last one has no upper limit.
     */
    public function __construct(
        public array $borderCantons = ['GR', 'TI', 'VS'],
        public array $oldRegimeTariffs = ['A', 'B', 'C', 'H'],
        public array $newRegimeTariffs = ['R', 'S', 'T', 'U'],
        public string $transitionalTo = '2023-07-17',
        public int $maximumNightsAway = 45,
        public string $franchigiaEur = self::DefaultFranchigiaEur,
        public string $swissSharePercent = self::DefaultSwissSharePercent,
        public array $irpefBrackets = [
            ['upto' => '28000', 'rate' => '23'],
            ['upto' => '50000', 'rate' => '35'],
            ['upto' => null, 'rate' => '43'],
        ],
        public string $warningPercent = '20',
        public string $criticalPercent = '23',
        public string $breachPercent = '25',
        public ?string $chfEurRate = null,
    ) {}

    public static function fromSets(LegalParameterSet $italy, ?LegalParameterSet $tax = null): self
    {
        $defaults = new self;
        $values = $tax?->values ?? [];

        return new self(
            borderCantons: array_values($italy->optional('border_cantons', $defaults->borderCantons)),
            oldRegimeTariffs: array_values($italy->optional('old_regime_tariffs', $defaults->oldRegimeTariffs)),
            newRegimeTariffs: array_values($italy->optional('new_regime_tariffs', $defaults->newRegimeTariffs)),
            transitionalTo: (string) $italy->optional('transitional_to', $defaults->transitionalTo),
            maximumNightsAway: (int) $italy->optional('maximum_nights_away_per_year', $defaults->maximumNightsAway),
            franchigiaEur: (string) ($values['franchigia_eur'] ?? $defaults->franchigiaEur),
            swissSharePercent: (string) ($values['swiss_share_percent'] ?? $italy->optional('swiss_share_percent', $defaults->swissSharePercent)),
            irpefBrackets: $values['irpef_brackets'] ?? $defaults->irpefBrackets,
            warningPercent: (string) ($values['telework_warning_percent'] ?? $defaults->warningPercent),
            criticalPercent: (string) ($values['telework_critical_percent'] ?? $defaults->criticalPercent),
            breachPercent: (string) ($values['telework_breach_percent'] ?? $defaults->breachPercent),
            chfEurRate: isset($values['chf_eur_average_rate']) ? (string) $values['chf_eur_average_rate'] : null,
        );
    }
}
