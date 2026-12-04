<?php

declare(strict_types=1);

namespace Modules\GroupConsolidation\Domain\Services;

use Modules\GroupConsolidation\Domain\Data\Rates;
use Modules\GroupConsolidation\Domain\Data\TranslatedLine;
use Modules\GroupConsolidation\Domain\Data\TranslationResult;
use Modules\GroupConsolidation\Domain\Data\TrialBalanceLine;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\RateType;
use Modules\GroupConsolidation\Domain\Support\Dec;

/**
 * Current rate method (OIC 17 / IAS 21 / Swiss GAAP FER 30): assets and liabilities at the closing rate, revenues and expenses at the period average
 * rate, equity at the historical rate of the contribution or acquisition. The translated trial balance does not balance by construction; the difference is
 * the Cumulative Translation Adjustment reserve, derived as
 *
 *   CTA = net assets at closing rate - equity at historical rate - result at average rate
 *
 * and booked in consolidated equity so that every translated entity balances exactly.
 */
final class CurrencyTranslator
{
    public function translate(string $nodeId, string $localCurrency, string $presentationCurrency, Rates $rates, array $lines): TranslationResult
    {
        $sameCurrency = $localCurrency === $presentationCurrency;
        $effective = $sameCurrency ? Rates::identity() : $rates;

        $translated = [];
        $opening = [];

        $assets = Dec::zero();
        $liabilityDc = Dec::zero();
        $equityDc = Dec::zero();
        $profitLossDc = Dec::zero();

        /** @var TrialBalanceLine $line */
        foreach ($lines as $line) {
            $type = $this->rateTypeOf($line->nature);

            if ($line->isMemo()) {
                $memo = Dec::mul($line->balance, $effective->closing);
                $translated[] = $this->make($line, RateType::Closing, $effective->closing, $memo);

                continue;
            }

            $amount = Dec::mul($line->balance, $this->rate($effective, $type));
            $translated[] = $this->make($line, $type, $this->rate($effective, $type), $amount);

            switch ($line->nature) {
                case AccountNature::Asset:
                    $assets = Dec::add($assets, $amount);
                    break;
                case AccountNature::Liability:
                    $liabilityDc = Dec::add($liabilityDc, $amount);
                    break;
                case AccountNature::Equity:
                    $equityDc = Dec::add($equityDc, $amount);
                    break;
                default:
                    $profitLossDc = Dec::add($profitLossDc, $amount);
            }

            if ($line->openingBalance !== null && $line->nature->isBalanceSheet()) {
                $openingRate = $effective->openingOrClosing();
                $opening[] = new TranslatedLine(
                    $line->accountCode,
                    $line->groupCode,
                    $line->nature,
                    $line->openingBalance,
                    RateType::Opening,
                    $openingRate,
                    Dec::mul($line->openingBalance, $openingRate),
                    $line->counterpartyNodeId,
                    $line->icTag,
                );
            }
        }

        $liabilities = Dec::neg($liabilityDc);
        $equity = Dec::neg($equityDc);
        $netIncome = Dec::neg($profitLossDc);
        $netAssets = Dec::sub($assets, $liabilities);

        $cta = $sameCurrency ? Dec::zero() : Dec::sub(Dec::sub($netAssets, $equity), $netIncome);

        return new TranslationResult(
            $nodeId,
            $localCurrency,
            $presentationCurrency,
            $effective,
            $translated,
            $opening,
            $assets,
            $liabilities,
            $equity,
            $netIncome,
            $netAssets,
            $cta,
        );
    }

    public function rateTypeOf(AccountNature $nature): RateType
    {
        return match ($nature) {
            AccountNature::Asset, AccountNature::Liability => RateType::Closing,
            AccountNature::Equity => RateType::Historical,
            AccountNature::Revenue, AccountNature::Expense => RateType::Average,
        };
    }

    private function rate(Rates $rates, RateType $type): string
    {
        return match ($type) {
            RateType::Closing => $rates->closing,
            RateType::Average => $rates->average,
            RateType::Historical => $rates->historical,
            RateType::Opening => $rates->openingOrClosing(),
        };
    }

    private function make(TrialBalanceLine $line, RateType $type, string $rate, string $translated): TranslatedLine
    {
        return new TranslatedLine(
            $line->accountCode,
            $line->groupCode,
            $line->nature,
            $line->balance,
            $type,
            $rate,
            $translated,
            $line->counterpartyNodeId,
            $line->icTag,
        );
    }
}
