<?php

declare(strict_types=1);

namespace Modules\FiscalEngine\Contracts;

use Carbon\CarbonImmutable;
use Modules\FiscalEngine\Models\FiscalRule;

/**
 * Country strategy of the shared fiscal engine. An implementation answers the questions every fiscal flow asks (which VAT rates
 * apply on a supply date, which tax a supply bears, is stamp duty due, how much is withheld) and delegates to the services of the
 * country module instead of repeating their logic.
 */
interface FiscalEngineInterface
{
    /**
     * ISO 3166-1 alpha-2 code of the country this engine serves.
     */
    public function country(): string;

    /**
     * The VAT rates in force on a supply date, as percentages with two decimals keyed by rate code (standard, reduced, ...).
     *
     * @return array<string, string>
     */
    public function vatRates(CarbonImmutable $on): array;

    /**
     * Resolves the tax treatment of a supply (rate, regime, place of supply).
     *
     * @param  array<string, mixed>  $input
     * @return array<string, mixed>
     */
    public function resolveTax(array $input): array;

    /**
     * Stamp duty on a document whose amount is not subject to VAT.
     *
     * @return array{due: bool, amount: string, threshold: string|null}
     */
    public function stampDuty(string $exemptAmount, CarbonImmutable $on): array;

    /**
     * Tax withheld at source on a gross amount (the rate is the rule of the given code valid on the date).
     *
     * @return array{code: string, rate: string, gross: string, withheld: string, net: string}
     */
    public function withholding(string $grossAmount, string $code, CarbonImmutable $on): array;

    /**
     * The raw effective-dated rule of a type and code, null when the table has no row for the date.
     */
    public function rule(string $ruleType, string $code, CarbonImmutable $on): ?FiscalRule;
}
