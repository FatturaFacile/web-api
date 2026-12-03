<?php

declare(strict_types=1);

namespace Modules\VoiceAssistants\Application\Services;

use App\Models\Contact;
use App\Models\User;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Enterprise\MultiTenant\Services\ModuleAccessGate;
use Modules\AccountsPayable\Models\ApOpenItem;
use Modules\Invoicing\Models\ReceivableItem;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Treasury\Models\BankAccount;
use Modules\Treasury\Models\CashRegister;
use Modules\Workflow\Services\WorkflowInboxService;

/**
 * Reads the real tenant figures behind the executive voice intents: liquidity (bank accounts and cash registers), revenue of the month against the same
 * stretch of the previous month, overdue receivables with the top debtors, the supplier payables that fall due soon and the approvals waiting for the
 * user. Every section is returned as null when its module has no data or when the user has no access to it, so the briefing simply skips it.
 */
final class ExecutiveFinanceReader
{
    private const array OPEN_RECEIVABLE_STATUSES = ['open', 'partially_paid', 'overdue', 'disputed'];

    public function __construct(private readonly TenantContext $tenants, private readonly ModuleAccessGate $gate, private readonly WorkflowInboxService $inbox) {}

    public function currency(): string
    {
        return strtoupper((string) ($this->tenants->getTenant()?->default_currency ?: 'CHF'));
    }

    /**
     * @return array{total: float, currency: string, accounts: int, cash_registers: int, by_currency: array<string, float>}|null
     */
    public function liquidity(User $user): ?array
    {
        if (! $this->allowed($user, 'treasury')) {
            return null;
        }

        $byCurrency = [];
        $accounts = 0;
        $registers = 0;

        foreach (BankAccount::query()->where('is_active', true)->get(['currency', 'current_balance']) as $account) {
            $currency = strtoupper((string) ($account->currency ?: $this->currency()));
            $byCurrency[$currency] = ($byCurrency[$currency] ?? 0.0) + (float) $account->current_balance;
            $accounts++;
        }

        foreach (CashRegister::query()->where('is_active', true)->get(['currency', 'current_balance']) as $register) {
            $currency = strtoupper((string) ($register->currency ?: $this->currency()));
            $byCurrency[$currency] = ($byCurrency[$currency] ?? 0.0) + (float) $register->current_balance;
            $registers++;
        }

        if ($accounts + $registers === 0) {
            return null;
        }

        $currency = $this->currency();

        return [
            'total' => round($byCurrency[$currency] ?? 0.0, 2),
            'currency' => $currency,
            'accounts' => $accounts,
            'cash_registers' => $registers,
            'by_currency' => array_map(static fn (float $value): float => round($value, 2), $byCurrency),
        ];
    }

    /**
     * @return array{current: float, previous: float, difference: float, percent: float|null, trend: string, currency: string, invoices: int}|null
     */
    public function monthlyRevenue(User $user): ?array
    {
        if (! $this->allowed($user, 'invoicing')) {
            return null;
        }

        $today = CarbonImmutable::today();
        $start = $today->startOfMonth();
        $previousStart = $start->subMonthNoOverflow();
        $previousEnd = $previousStart->addDays(min($today->day, $previousStart->daysInMonth) - 1);

        $current = $this->revenueBetween($start, $today);
        $previous = $this->revenueBetween($previousStart, $previousEnd);

        if ($current['invoices'] === 0 && $previous['invoices'] === 0) {
            return null;
        }

        $difference = round($current['total'] - $previous['total'], 2);
        $percent = $previous['total'] > 0.0 ? round($difference / $previous['total'] * 100, 1) : null;

        return [
            'current' => $current['total'],
            'previous' => $previous['total'],
            'difference' => $difference,
            'percent' => $percent,
            'trend' => abs($difference) < 0.005 ? 'flat' : ($difference > 0 ? 'up' : 'down'),
            'currency' => $this->currency(),
            'invoices' => $current['invoices'],
        ];
    }

    /**
     * @return array{count: int, total: float, currency: string, debtors: list<array{name: string, amount: float}>}|null null when the user cannot read the receivables
     */
    public function overdueReceivables(User $user, int $top = 3): ?array
    {
        if (! $this->allowed($user, 'invoicing')) {
            return null;
        }

        $today = CarbonImmutable::today();
        $items = ReceivableItem::query()
            ->whereIn('status', self::OPEN_RECEIVABLE_STATUSES)
            ->where('open_amount', '>', 0)
            ->whereDate('due_date', '<', $today->toDateString())
            ->get(['customer_id', 'open_amount']);

        $byCustomer = [];

        foreach ($items as $item) {
            $key = (string) $item->customer_id;
            $byCustomer[$key] = ($byCustomer[$key] ?? 0.0) + (float) $item->open_amount;
        }

        arsort($byCustomer);
        $topIds = array_slice(array_keys($byCustomer), 0, max(0, $top));
        $names = Contact::query()->whereIn('id', $topIds)->get()->mapWithKeys(static fn (Contact $contact): array => [(string) $contact->id => self::contactName($contact)])->all();

        $debtors = [];

        foreach ($topIds as $id) {
            $debtors[] = ['name' => $names[$id] ?? '-', 'amount' => round($byCustomer[$id], 2)];
        }

        return [
            'count' => $items->count(),
            'total' => round(array_sum($byCustomer), 2),
            'currency' => $this->currency(),
            'debtors' => $debtors,
        ];
    }

    /**
     * @return array{count: int, total: float, currency: string, days: int}|null
     */
    public function upcomingPayables(User $user, int $days): ?array
    {
        if (! $this->allowed($user, 'accounts_payable')) {
            return null;
        }

        $today = CarbonImmutable::today();
        $rows = ApOpenItem::query()
            ->whereNotIn('status', ['paid'])
            ->where('open_amount', '>', 0)
            ->whereDate('due_date', '>=', $today->toDateString())
            ->whereDate('due_date', '<=', $today->addDays($days)->toDateString())
            ->get(['open_amount']);

        if ($rows->isEmpty()) {
            return null;
        }

        return ['count' => $rows->count(), 'total' => round((float) $rows->sum('open_amount'), 2), 'currency' => $this->currency(), 'days' => $days];
    }

    /**
     * @return array{pending: int, overdue: int}|null
     */
    public function pendingApprovals(User $user): ?array
    {
        $summary = $this->inbox->summary($user);

        if ((int) $summary['pending'] === 0) {
            return null;
        }

        return ['pending' => (int) $summary['pending'], 'overdue' => (int) $summary['overdue']];
    }

    /**
     * Net revenue of the issued invoices of a period: credit notes subtract.
     *
     * @return array{total: float, invoices: int}
     */
    private function revenueBetween(CarbonImmutable $from, CarbonImmutable $to): array
    {
        $rows = SalesInvoice::query()
            ->whereDate('date', '>=', $from->toDateString())
            ->whereDate('date', '<=', $to->toDateString())
            ->where(static function ($query): void {
                $query->where('status', 'posted')->orWhereNotNull('posted_at');
            })
            ->where('invoice_type', '!=', 'proforma')
            ->get(['invoice_type', 'total_net']);

        $total = 0.0;

        foreach ($rows as $row) {
            $total += $row->invoice_type === 'credit_note' ? -abs((float) $row->total_net) : (float) $row->total_net;
        }

        return ['total' => round($total, 2), 'invoices' => $rows->count()];
    }

    private function allowed(User $user, string $module): bool
    {
        return $this->gate->allows($user, $this->tenants->getTenantId(), $module, 'read');
    }

    private static function contactName(Contact $contact): string
    {
        $company = trim((string) $contact->company_name);

        if ($company !== '') {
            return $company;
        }

        $person = trim(((string) $contact->first_name).' '.((string) $contact->last_name));

        return $person !== '' ? $person : '-';
    }
}
