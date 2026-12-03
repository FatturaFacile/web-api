<?php

declare(strict_types=1);

use Modules\GroupConsolidation\Domain\Data\ConsolidationResult;
use Modules\GroupConsolidation\Domain\Data\JournalDraft;
use Modules\GroupConsolidation\Domain\Data\NodeInfo;
use Modules\GroupConsolidation\Domain\Data\TrialBalanceLine;
use Modules\GroupConsolidation\Domain\Enums\AccountNature;
use Modules\GroupConsolidation\Domain\Enums\ConsolidationMethod;
use Modules\GroupConsolidation\Domain\Enums\GoodwillPolicy;
use Modules\GroupConsolidation\Domain\Enums\IcTag;

/**
 * A node of the ownership tree with sensible defaults (full consolidation, 100% held, amortized over 5 years, 12% tax).
 */
function gcNode(
    string $id,
    ?string $parent = 'H',
    string $currency = 'CHF',
    string $direct = '100',
    ?string $effective = null,
    ConsolidationMethod $method = ConsolidationMethod::Full,
    ?string $acquisitionDate = null,
    string $cost = '0',
    string $netEquity = '0',
    string $stepUp = '0',
    GoodwillPolicy $policy = GoodwillPolicy::Amortize,
    ?int $years = 5,
    string $tax = '12',
): NodeInfo {
    $effective ??= $direct;

    return new NodeInfo(
        $id,
        $id === 'H' ? 'Holding' : 'Entity '.$id,
        $parent,
        $currency,
        $direct,
        $effective,
        bcsub('100', $effective, 4),
        $method,
        $acquisitionDate,
        $cost,
        $netEquity,
        $stepUp,
        $policy,
        $years,
        $tax,
    );
}

/**
 * A trial balance line; the balance is debit minus credit.
 */
function gcLine(string $code, AccountNature $nature, string $balance, ?string $counterparty = null, ?IcTag $tag = null, ?string $opening = null): TrialBalanceLine
{
    return new TrialBalanceLine($code, 'Account '.$code, $code, $nature, $balance, $opening, $counterparty, $tag);
}

/**
 * The lines of a journal of the result as "account:node => amount" pairs, in booking order.
 *
 * @return array<string, string>
 */
function gcJournalMap(JournalDraft $journal): array
{
    $map = [];

    foreach ($journal->lines as $line) {
        $map[$line->accountCode.':'.$line->nodeId] = $line->amount;
    }

    return $map;
}

/**
 * The first journal of a phase of the result.
 */
function gcPhase(ConsolidationResult $result, string $phase): ?JournalDraft
{
    foreach ($result->journals as $journal) {
        if ($journal->phase->value === $phase) {
            return $journal;
        }
    }

    return null;
}
