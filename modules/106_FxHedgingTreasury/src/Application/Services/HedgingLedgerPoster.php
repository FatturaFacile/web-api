<?php

declare(strict_types=1);

namespace Modules\FxHedgingTreasury\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\FxHedgingTreasury\Domain\Enums\EntryStatus;
use Modules\FxHedgingTreasury\Domain\Enums\HedgingAccountRole;
use Modules\FxHedgingTreasury\Domain\Exceptions\FxHedgingException;
use Modules\FxHedgingTreasury\Models\AccountingEntry;
use Modules\FxHedgingTreasury\Models\AccountMapping;
use Modules\GeneralLedger\Contracts\DoubleEntryPostingServiceInterface;
use Modules\GeneralLedger\Exceptions\FiscalPeriodException;
use Modules\GeneralLedger\Exceptions\LedgerPostingException;
use Modules\GeneralLedger\Models\JournalEntry;
use Modules\GeneralLedger\Services\FiscalPeriodResolver;
use Modules\Treasury\Currency\Domain\Support\Dec;

/**
 * Posts the entries of the module to the general ledger (Mod 012). The ledger account of every role comes from the tenant mapping; a missing
 * mapping refuses the posting (422) and names the roles: nothing is booked to an invented account.
 */
final readonly class HedgingLedgerPoster
{
    public function __construct(
        private DoubleEntryPostingServiceInterface $posting,
        private FiscalPeriodResolver $periods,
        private TenantProfile $profile,
    ) {}

    /**
     * @param  list<HedgingAccountRole>  $roles
     * @return array<string, string> role value => ledger account id
     *
     * @throws FxHedgingException account_mapping_missing
     */
    public function accountsFor(array $roles): array
    {
        $values = array_values(array_unique(array_map(static fn (HedgingAccountRole $role): string => $role->value, $roles)));
        /** @var array<string, string> $map */
        $map = AccountMapping::query()->whereIn('role', $values)->pluck('account_id', 'role')->map(static fn (mixed $id): string => (string) $id)->all();
        $missing = array_values(array_diff($values, array_keys($map)));

        if ($missing !== []) {
            throw FxHedgingException::because('account_mapping_missing', ['roles' => implode(', ', $missing)]);
        }

        return $map;
    }

    /**
     * Posts a proposed entry (once: a posted entry is returned as it is).
     */
    public function postEntry(AccountingEntry $entry, ?string $actorId): AccountingEntry
    {
        if ($entry->status === EntryStatus::Posted) {
            return $entry;
        }

        $rows = $entry->lines;
        $roles = array_map(static fn (array $line): HedgingAccountRole => HedgingAccountRole::from((string) $line['role']), $rows);
        $accounts = $this->accountsFor($roles);

        $lines = array_map(static fn (array $line): array => [
            'account_id' => $accounts[(string) $line['role']],
            'debit' => (string) $line['debit'],
            'credit' => (string) $line['credit'],
            'description' => (string) $line['description'],
        ], $rows);

        $journal = $this->postLines($entry->entry_date->toDateString(), 'fx_hedging_entry', (string) $entry->getKey(), (string) $entry->description, $lines, $actorId);

        $entry->forceFill([
            'status' => EntryStatus::Posted->value,
            'journal_entry_id' => (string) $journal->getKey(),
            'posted_at' => CarbonImmutable::now(),
        ])->save();

        return $entry;
    }

    /**
     * @param  list<array{account_id: string, debit: string, credit: string, description: string}>  $lines
     *
     * @throws FxHedgingException fiscal_period_unavailable, ledger_posting_failed, entry_not_balanced
     */
    public function postLines(string $date, string $sourceType, string $sourceId, string $description, array $lines, ?string $actorId): JournalEntry
    {
        $debit = '0';
        $credit = '0';

        foreach ($lines as $line) {
            $debit = Dec::add($debit, $line['debit']);
            $credit = Dec::add($credit, $line['credit']);
        }

        if (Dec::cmp(Dec::money($debit), Dec::money($credit)) !== 0) {
            throw FxHedgingException::because('entry_not_balanced', ['debit' => Dec::money($debit), 'credit' => Dec::money($credit)]);
        }

        $currency = $this->profile->reportingCurrency();
        $tenantId = $this->profile->tenantId();

        try {
            $period = $this->periods->forDate($tenantId, $date);

            return DB::transaction(fn (): JournalEntry => $this->posting->createAndPost([
                'tenant_id' => $tenantId,
                'fiscal_period_id' => (string) $period->id,
                'posting_date' => $date,
                'document_date' => $date,
                'journal_type' => 'adjusting',
                'description' => $description,
                'source_document_type' => $sourceType,
                'source_document_id' => $sourceId,
                'bank_balance_managed' => true,
                'lines' => array_map(static fn (array $line): array => [
                    'account_id' => $line['account_id'],
                    'debit_amount' => $line['debit'],
                    'credit_amount' => $line['credit'],
                    'description' => $line['description'],
                    'currency' => $currency,
                ], $lines),
            ], $actorId));
        } catch (FiscalPeriodException $exception) {
            throw FxHedgingException::because('fiscal_period_unavailable', ['reason' => $exception->getMessage()]);
        } catch (LedgerPostingException $exception) {
            throw FxHedgingException::because('ledger_posting_failed', ['reason' => $exception->getMessage()]);
        }
    }
}
