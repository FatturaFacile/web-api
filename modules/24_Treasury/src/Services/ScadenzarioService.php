<?php

declare(strict_types=1);

namespace Modules\Treasury\Services;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\GeneralLedger\Services\Tax\Decimal;
use Modules\Invoicing\Models\ReceivableItem;
use Modules\Treasury\Models\F24Delegation;
use Modules\Treasury\Services\F24\F24DeadlineCalendar;

/**
 * One calendar of everything that falls due in a period: what customers owe (receivable items), what the company owes
 * suppliers (open payable items) and the F24 payments (delegations not yet paid, and the statutory deadlines that have no
 * delegation yet). Amounts are summed per currency and never mixed.
 */
final readonly class ScadenzarioService
{
    public const int MaxEntries = 500;

    public function __construct(private F24DeadlineCalendar $f24) {}

    /**
     * @param  list<string>  $sources  receivables, payables, f24
     * @return array{entries: list<array<string, mixed>>, summary: array<string, array{in: string, out: string, net: string}>, truncated: bool}
     */
    public function between(CarbonImmutable $from, CarbonImmutable $to, array $sources): array
    {
        $today = now()->toDateString();
        $entries = [];

        if (in_array('receivables', $sources, true)) {
            foreach ($this->receivables($from, $to) as $entry) {
                $entries[] = $entry;
            }
        }

        if (in_array('payables', $sources, true)) {
            foreach ($this->payables($from, $to) as $entry) {
                $entries[] = $entry;
            }
        }

        if (in_array('f24', $sources, true)) {
            foreach ($this->f24($from, $to) as $entry) {
                $entries[] = $entry;
            }
        }

        usort($entries, static fn (array $a, array $b): int => [$a['due_date'], $a['source']] <=> [$b['due_date'], $b['source']]);
        $truncated = count($entries) > self::MaxEntries;
        $entries = array_slice($entries, 0, self::MaxEntries);
        $entries = array_map(static fn (array $entry): array => [...$entry, 'overdue' => $entry['due_date'] < $today], $entries);

        return ['entries' => $entries, 'summary' => $this->summarise($entries), 'truncated' => $truncated];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function receivables(CarbonImmutable $from, CarbonImmutable $to): array
    {
        return ReceivableItem::query()->with('customer')
            ->whereBetween('due_date', [$from->toDateString(), $to->toDateString()])
            ->where('open_amount', '>', 0)
            ->whereNotIn('status', [ReceivableItem::StatusPaid, ReceivableItem::StatusWrittenOff])
            ->orderBy('due_date')->limit(self::MaxEntries + 1)->get()
            ->map(fn (ReceivableItem $item): array => [
                'source' => 'receivable', 'id' => (string) $item->id, 'direction' => 'in', 'due_date' => $item->due_date->toDateString(),
                'amount' => (string) $item->open_amount, 'currency' => $item->currency, 'label' => (string) $item->document_number,
                'counterparty' => $this->name($item->customer), 'status' => $item->status,
            ])->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function payables(CarbonImmutable $from, CarbonImmutable $to): array
    {
        return ApOpenItem::query()->with('supplier')
            ->whereBetween('due_date', [$from->toDateString(), $to->toDateString()])
            ->where('open_amount', '>', 0)
            ->where('status', '!=', 'paid')
            ->orderBy('due_date')->limit(self::MaxEntries + 1)->get()
            ->map(fn (ApOpenItem $item): array => [
                'source' => 'payable', 'id' => (string) $item->id, 'direction' => 'out', 'due_date' => $item->due_date->toDateString(),
                'amount' => (string) $item->open_amount, 'currency' => $item->currency, 'label' => (string) $item->document_number,
                'counterparty' => $this->name($item->supplier), 'status' => $item->status,
            ])->all();
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function f24(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $delegations = F24Delegation::query()
            ->whereBetween('payment_date', [$from->toDateString(), $to->toDateString()])
            ->whereNotIn('status', [F24Delegation::PAID, F24Delegation::SETTLED])
            ->get();
        $entries = $delegations->map(static fn (F24Delegation $d): array => [
            'source' => 'f24_delegation', 'id' => (string) $d->id, 'direction' => 'out', 'due_date' => $d->payment_date->toDateString(),
            'amount' => (string) $d->total_payable, 'currency' => 'EUR', 'label' => trim($d->taxpayer_name.' '.$d->taxpayer_first_name),
            'counterparty' => null, 'status' => $d->status,
        ])->all();

        $planned = F24Delegation::query()->whereBetween('payment_date', [$from->toDateString(), $to->toDateString()])->pluck('payment_date')
            ->map(static fn ($date): string => $date->toDateString())->all();

        foreach (range($from->year, $to->year) as $year) {
            foreach ($this->f24->forYear($year) as $deadline) {
                if ($deadline['due_date'] < $from->toDateString() || $deadline['due_date'] > $to->toDateString() || in_array($deadline['due_date'], $planned, true)) {
                    continue;
                }

                $entries[] = [
                    'source' => 'f24_deadline', 'id' => $deadline['key'], 'direction' => 'out', 'due_date' => $deadline['due_date'],
                    'amount' => null, 'currency' => 'EUR', 'label' => __("f24_deadlines.kinds.{$deadline['kind']}", ['period' => $deadline['period']]),
                    'counterparty' => null, 'status' => 'planned',
                ];
            }
        }

        return $entries;
    }

    /**
     * @param  list<array<string, mixed>>  $entries
     * @return array<string, array{in: string, out: string, net: string}>
     */
    private function summarise(array $entries): array
    {
        $summary = [];

        foreach ($entries as $entry) {
            if ($entry['amount'] === null) {
                continue;
            }

            $currency = (string) $entry['currency'];
            $summary[$currency] ??= ['in' => '0.00', 'out' => '0.00', 'net' => '0.00'];
            $summary[$currency][$entry['direction']] = Decimal::add($summary[$currency][$entry['direction']], (string) $entry['amount']);
        }

        foreach ($summary as $currency => $totals) {
            $summary[$currency]['net'] = Decimal::sub($totals['in'], $totals['out']);
        }

        return $summary;
    }

    private function name(?Contact $contact): ?string
    {
        if ($contact === null) {
            return null;
        }

        return (string) ($contact->company_name ?: trim($contact->first_name.' '.$contact->last_name));
    }
}
