<?php

declare(strict_types=1);

namespace Modules\HumanResources\Services\TimeTracking;

use App\Models\User;
use Carbon\CarbonImmutable;
use Illuminate\Support\Collection;
use Illuminate\Support\Facades\DB;
use Illuminate\Validation\ValidationException;
use Modules\HumanResources\Models\OvertimeRule;
use Modules\HumanResources\Models\TimeBankEntry;
use Modules\HumanResources\Models\TimeRecordingProfile;

/**
 * The time bank (banca ore / TOIL): overtime of eligible rules is converted into time off credits, time off taken is a
 * debit, HR can enter an opening balance and manual adjustments (always with a reason). The ledger is append-only and
 * nothing is written into a closed month (TimePeriodClosingService). Credits expire after the months set on the
 * recording profile, the oldest credit being consumed first, and the balance never counts an expired credit. The cap of
 * the profile limits the credits taken from overtime.
 */
final class TimeBankService
{
    public function __construct(
        private readonly OvertimeCalculator $overtime,
        private readonly TimePeriodClosingService $closings,
    ) {}

    /**
     * The balance at a day: the ledger lines minus the credits that have expired and are not yet consumed.
     *
     * @return array{balance_minutes: int, ledger_minutes: int, expired_minutes: int, expiring: list<array{minutes: int, expires_on: string}>, cap_minutes: int|null, expiry_months: int|null}
     */
    public function balance(string $userId, ?CarbonImmutable $asOf = null): array
    {
        $asOf ??= CarbonImmutable::today();
        $entries = $this->entries($userId);
        $lots = $this->lots($entries);
        $ledger = (int) $entries->sum('minutes');
        $expired = 0;
        $expiring = [];

        foreach ($lots as $lot) {
            if ($lot['remaining'] <= 0 || $lot['expires_on'] === null) {
                continue;
            }

            if ($lot['expires_on'] < $asOf->toDateString()) {
                $expired += $lot['remaining'];
            } else {
                $expiring[] = ['minutes' => $lot['remaining'], 'expires_on' => $lot['expires_on']];
            }
        }

        usort($expiring, static fn (array $a, array $b): int => $a['expires_on'] <=> $b['expires_on']);
        $profile = $this->profile($userId);

        return [
            'balance_minutes' => $ledger - $expired,
            'ledger_minutes' => $ledger,
            'expired_minutes' => $expired,
            'expiring' => $expiring,
            'cap_minutes' => $profile?->time_bank_cap_minutes,
            'expiry_months' => $profile?->time_bank_expiry_months,
        ];
    }

    /**
     * Sets the cap and the credit lifetime of an employee on the recording profile (null removes the limit).
     */
    public function saveSettings(string $userId, ?int $capMinutes, ?int $expiryMonths): TimeRecordingProfile
    {
        $profile = TimeRecordingProfile::query()->where('user_id', $userId)->first() ?? new TimeRecordingProfile(['user_id' => $userId]);
        $profile->fill(['time_bank_cap_minutes' => $capMinutes, 'time_bank_expiry_months' => $expiryMonths])->save();

        return $profile;
    }

    /**
     * Opening balance, allowed once per employee.
     */
    public function openingBalance(User $actor, string $userId, int $minutes, CarbonImmutable $asOf, string $reason): TimeBankEntry
    {
        return $this->write($userId, $asOf, function () use ($actor, $userId, $minutes, $asOf, $reason): TimeBankEntry {
            if (TimeBankEntry::query()->where('user_id', $userId)->where('entry_type', TimeBankEntry::TypeOpening)->exists()) {
                throw ValidationException::withMessages(['minutes' => __('hcm_master_data.time_bank.opening_exists')]);
            }

            return $this->append($actor, $userId, TimeBankEntry::TypeOpening, $minutes, $asOf, null, null, 0, $reason);
        });
    }

    /**
     * Manual correction of the balance (positive or negative) with a mandatory reason.
     */
    public function adjust(User $actor, string $userId, int $minutes, CarbonImmutable $date, string $reason): TimeBankEntry
    {
        return $this->write($userId, $date, function () use ($actor, $userId, $minutes, $date, $reason): TimeBankEntry {
            if ($minutes === 0) {
                throw ValidationException::withMessages(['minutes' => __('hcm_master_data.time_bank.zero_minutes')]);
            }

            return $this->append($actor, $userId, TimeBankEntry::TypeAdjustment, $minutes, $date, null, null, 0, $reason);
        });
    }

    /**
     * Time off taken against the bank: refused when the balance does not cover it.
     */
    public function takeTimeOff(User $actor, string $userId, CarbonImmutable $date, int $minutes, ?string $reason): TimeBankEntry
    {
        return $this->write($userId, $date, function () use ($actor, $userId, $date, $minutes, $reason): TimeBankEntry {
            if ($minutes <= 0) {
                throw ValidationException::withMessages(['minutes' => __('hcm_master_data.time_bank.zero_minutes')]);
            }

            if ($this->balance($userId, $date)['balance_minutes'] < $minutes) {
                throw ValidationException::withMessages(['minutes' => __('hcm_master_data.time_bank.insufficient_balance')]);
            }

            return $this->append($actor, $userId, TimeBankEntry::TypeTimeOffDebit, -$minutes, $date, null, null, 0, $reason);
        });
    }

    /**
     * Converts the overtime of a month, of the rules that opted in, into credits. Idempotent: running it again books only
     * the difference to what the month has already credited (for instance after a correction of the records).
     *
     * @return array{month: string, credited_minutes: int, capped_minutes: int, entries: list<TimeBankEntry>}
     */
    public function convertOvertime(User $actor, User $employee, string $month): array
    {
        $from = CarbonImmutable::createFromFormat('Y-m-d', $month.'-01')->startOfDay();
        $to = $from->endOfMonth();
        $today = CarbonImmutable::today();
        $userId = (string) $employee->id;

        return $this->write($userId, $today, function () use ($actor, $employee, $userId, $month, $from, $to, $today): array {
            $totals = $this->overtime->calculate($employee, $from->toDateString(), $to->toDateString())['totals'];
            $rules = OvertimeRule::query()->where('time_bank_eligible', true)->get()->keyBy('code');
            $entries = [];
            $credited = 0;
            $capped = 0;

            foreach ($totals as $total) {
                $rule = $rules->get($total['rule_code']);

                if ($rule === null) {
                    continue;
                }

                $key = 'overtime:'.$month.':'.$rule->code;
                $target = (int) round($total['minutes'] * ((float) $rule->time_bank_credit_percent) / 100);
                // Only an increase is booked; a lower target after a correction of the records is fixed with a manual adjustment.
                $delta = $target - (int) TimeBankEntry::query()->where('user_id', $userId)->where('source_key', $key)->sum('minutes');

                if ($delta <= 0) {
                    continue;
                }

                $room = $this->capRoom($userId, $today);
                $allowed = $room === null ? $delta : min($delta, $room);
                $capped += $delta - $allowed;

                if ($allowed > 0) {
                    $entries[] = $this->append($actor, $userId, TimeBankEntry::TypeOvertimeCredit, $allowed, $today, $this->expiryFor($userId, $today), $key, $delta - $allowed, null);
                    $credited += $allowed;
                }
            }

            return ['month' => $month, 'credited_minutes' => $credited, 'capped_minutes' => $capped, 'entries' => $entries];
        });
    }

    /**
     * The lines of the ledger of an employee, newest first.
     *
     * @return Collection<int, TimeBankEntry>
     */
    public function ledger(string $userId, ?string $from, ?string $to): Collection
    {
        return TimeBankEntry::query()->where('user_id', $userId)
            ->when($from !== null, fn ($q) => $q->whereDate('effective_date', '>=', $from))
            ->when($to !== null, fn ($q) => $q->whereDate('effective_date', '<=', $to))
            ->orderByDesc('effective_date')->orderByDesc('created_at')->orderByDesc('id')->get();
    }

    /**
     * Runs a write under the lock of the employee, in a transaction, after the closing check and after booking the
     * expiry of the credits that have lapsed.
     *
     * @template T
     *
     * @param  callable(): T  $write
     * @return T
     */
    private function write(string $userId, CarbonImmutable $date, callable $write): mixed
    {
        $this->closings->assertDayOpen($date->toDateString());

        return DB::transaction(function () use ($userId, $write): mixed {
            User::query()->whereKey($userId)->lockForUpdate()->first();
            $this->settleExpiry($userId);

            return $write();
        });
    }

    /**
     * Books the lapsed credits as expiry lines dated today; skipped while today's month is closed (the balance already
     * excludes them).
     */
    private function settleExpiry(string $userId): void
    {
        $today = CarbonImmutable::today();

        if ($this->closings->isClosed($today->year, $today->month)) {
            return;
        }

        foreach ($this->lots($this->entries($userId)) as $lot) {
            if ($lot['remaining'] > 0 && $lot['expires_on'] !== null && $lot['expires_on'] < $today->toDateString()) {
                $this->append(null, $userId, TimeBankEntry::TypeExpiry, -$lot['remaining'], $today, null, 'expiry:'.$lot['id'], 0, null);
            }
        }
    }

    private function append(?User $actor, string $userId, string $type, int $minutes, CarbonImmutable $date, ?CarbonImmutable $expiresOn, ?string $key, int $capped, ?string $reason): TimeBankEntry
    {
        return TimeBankEntry::create([
            'user_id' => $userId, 'entry_type' => $type, 'minutes' => $minutes, 'effective_date' => $date->toDateString(),
            'expires_on' => $expiresOn?->toDateString(), 'source_key' => $key, 'capped_minutes' => $capped, 'reason' => $reason,
            'actor_id' => $actor?->id, 'actor_name' => $actor === null ? 'system' : (string) $actor->name,
        ]);
    }

    private function capRoom(string $userId, CarbonImmutable $day): ?int
    {
        $cap = $this->profile($userId)?->time_bank_cap_minutes;

        return $cap === null ? null : max(0, $cap - $this->balance($userId, $day)['balance_minutes']);
    }

    private function expiryFor(string $userId, CarbonImmutable $from): ?CarbonImmutable
    {
        $months = $this->profile($userId)?->time_bank_expiry_months;

        return $months === null ? null : $from->addMonthsNoOverflow($months);
    }

    private function profile(string $userId): ?TimeRecordingProfile
    {
        return TimeRecordingProfile::query()->where('user_id', $userId)->first();
    }

    /**
     * @return Collection<int, TimeBankEntry>
     */
    private function entries(string $userId): Collection
    {
        return TimeBankEntry::query()->where('user_id', $userId)->orderBy('effective_date')->orderBy('created_at')->orderBy('id')->get();
    }

    /**
     * Replays the ledger: every credit is a lot, debits consume the lots that expire first, an expiry line closes its lot.
     *
     * @param  Collection<int, TimeBankEntry>  $entries
     * @return list<array{id: string, remaining: int, expires_on: string|null}>
     */
    private function lots(Collection $entries): array
    {
        $lots = [];

        foreach ($entries as $entry) {
            if ($entry->minutes > 0) {
                $lots[] = ['id' => (string) $entry->id, 'remaining' => $entry->minutes, 'expires_on' => $entry->expires_on?->toDateString()];

                continue;
            }

            $debit = -$entry->minutes;
            $target = $entry->entry_type === TimeBankEntry::TypeExpiry && str_starts_with((string) $entry->source_key, 'expiry:') ? substr((string) $entry->source_key, 7) : null;

            if ($target !== null) {
                foreach ($lots as &$lot) {
                    if ($lot['id'] === $target) {
                        $lot['remaining'] = max(0, $lot['remaining'] - $debit);
                    }
                }
                unset($lot);

                continue;
            }

            $order = array_keys($lots);
            usort($order, static fn (int $a, int $b): int => [$lots[$a]['expires_on'] ?? '9999-12-31', $a] <=> [$lots[$b]['expires_on'] ?? '9999-12-31', $b]);

            foreach ($order as $index) {
                $take = min($debit, $lots[$index]['remaining']);
                $lots[$index]['remaining'] -= $take;
                $debit -= $take;

                if ($debit === 0) {
                    break;
                }
            }
        }

        return $lots;
    }
}
