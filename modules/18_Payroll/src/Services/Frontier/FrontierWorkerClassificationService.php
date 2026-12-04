<?php

declare(strict_types=1);

namespace Modules\Payroll\Services\Frontier;

/**
 * Decides between the old (transitional, taxed only in Switzerland) and the new (concurrent taxation) frontier regime,
 * or neither, from the hire/continuity dates, the Swiss canton of work, the permit, the 20 km zone of the municipality of
 * residence and the daily return. Pure: the rules come in as parameters, anomalies come out as codes the UI translates.
 */
final class FrontierWorkerClassificationService
{
    public function classify(EligibilityInput $input, FrontierRules $rules): FrontierClassification
    {
        $issues = [];

        $residentInItaly = strtoupper((string) $input->residenceCountry) === 'IT';
        $cantonOk = in_array(strtoupper((string) $input->workCanton), $rules->borderCantons, true);
        $permitOk = $input->permitType === null || strtoupper($input->permitType) === 'G';
        $returnsOk = $input->returnsDaily !== false;
        $nightsOk = $input->nightsAway <= $rules->maximumNightsAway;

        if (! $residentInItaly) {
            $issues[] = 'residence_not_italy';
        }

        if (! $cantonOk) {
            $issues[] = 'canton_not_border';
        }

        if (! $permitOk) {
            $issues[] = 'permit_not_g';
        }

        if ($input->municipalityInZone === false) {
            $issues[] = 'municipality_outside_zone';
        } elseif ($input->municipalityInZone === null) {
            $issues[] = 'municipality_unverified';
        }

        if (! $returnsOk) {
            $issues[] = 'not_daily_return';
        }

        if (! $nightsOk) {
            $issues[] = 'nights_away_exceeded';
        }

        $covered = $residentInItaly && $cantonOk && $permitOk && $input->municipalityInZone !== false && $returnsOk && $nightsOk;
        $suggested = $covered ? $this->regimeByDate($input, $rules, $issues) : FrontierRegime::NotCovered;
        $effective = $input->storedRegime ?? $suggested;

        if ($input->storedRegime !== null && $input->storedRegime !== $suggested) {
            $issues[] = 'regime_mismatch';
        }

        $tariff = strtoupper((string) $input->tariffLetter);
        $expected = match ($effective) {
            FrontierRegime::Old => $rules->oldRegimeTariffs,
            FrontierRegime::New => $rules->newRegimeTariffs,
            FrontierRegime::NotCovered => null,
        };

        if ($expected !== null && $tariff !== '' && ! in_array($tariff, $expected, true)) {
            $issues[] = 'tariff_mismatch';
        }

        return new FrontierClassification($suggested, $effective, array_values(array_unique($issues)));
    }

    /**
     * The workers already employed on the cut-off date, without an interruption, are in the transitional regime.
     *
     * @param  list<string>  $issues
     */
    private function regimeByDate(EligibilityInput $input, FrontierRules $rules, array &$issues): FrontierRegime
    {
        $start = $input->continuousSince ?? $input->statusValidFrom;

        if ($start === null) {
            $issues[] = 'status_date_missing';

            return FrontierRegime::New;
        }

        if ($start > $rules->transitionalTo) {
            $issues[] = 'hired_after_transition';

            return FrontierRegime::New;
        }

        if ($input->employmentInterrupted) {
            $issues[] = 'continuity_interrupted';

            return FrontierRegime::New;
        }

        return FrontierRegime::Old;
    }
}
