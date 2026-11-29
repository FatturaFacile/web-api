<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Carbon\CarbonImmutable;
use Illuminate\Database\Eloquent\Collection;
use Illuminate\Support\Arr;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;
use Modules\NutritionPractice\Domain\Exceptions\NutritionException;
use Modules\NutritionPractice\Models\CarePackage;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Care packages: the first visit plus N follow-ups. Every visit recorded against a package consumes one; the next recommended visit date moves forward
 * by the follow-up interval and the package completes when no visit is left.
 */
final class PackageService
{
    private const array FIELDS = [
        'name', 'follow_up_visits_included', 'total_price', 'currency', 'validity_expires_at', 'follow_up_interval_days', 'next_recommended_visit_date',
        'reminder_channel', 'reminder_days_before',
    ];

    /**
     * @return Collection<int, CarePackage>
     */
    public function forRecord(string $recordId): Collection
    {
        return CarePackage::query()->where('nutrition_record_id', $recordId)->orderByDesc('created_at')->get();
    }

    /**
     * @throws NutritionException package_not_found
     */
    public function find(string $id): CarePackage
    {
        return CarePackage::query()->find($id) ?? throw NutritionException::because('package_not_found', [], 404);
    }

    /**
     * @param  array<string, mixed>  $data
     *
     * @throws NutritionException record_not_found
     */
    public function create(string $recordId, array $data, ?string $userId): CarePackage
    {
        $record = NutritionRecord::query()->find($recordId) ?? throw NutritionException::because('record_not_found', [], 404);
        $followUps = (int) ($data['follow_up_visits_included'] ?? 0);

        return CarePackage::query()->create(Arr::only($data, self::FIELDS) + [
            'tenant_id' => (string) $record->tenant_id,
            'nutrition_record_id' => (string) $record->id,
            'follow_up_visits_included' => $followUps,
            'total_visits_count' => $followUps + 1,
            'used_visits_count' => 0,
            'remaining_visits_count' => $followUps + 1,
            'follow_up_interval_days' => (int) ($data['follow_up_interval_days'] ?? config('nutrition_practice.reminders.follow_up_interval_days')),
            'reminder_channel' => $data['reminder_channel'] ?? ReminderChannel::EMAIL->value,
            'reminder_days_before' => (int) ($data['reminder_days_before'] ?? config('nutrition_practice.reminders.default_days_before')),
            'status' => PackageStatus::ACTIVE->value,
            'created_by' => $userId,
        ])->refresh();
    }

    /**
     * Only the commercial and reminder settings change; the visit counters are driven by the recorded visits.
     *
     * @param  array<string, mixed>  $data
     *
     * @throws NutritionException package_not_found, package_closed
     */
    public function update(string $id, array $data): CarePackage
    {
        $package = $this->find($id);

        if ($package->status !== PackageStatus::ACTIVE) {
            throw NutritionException::because('package_closed');
        }

        $changes = Arr::only($data, ['name', 'total_price', 'validity_expires_at', 'follow_up_interval_days', 'next_recommended_visit_date', 'reminder_channel', 'reminder_days_before']);
        $package->update($changes);

        return $package->refresh();
    }

    /**
     * @throws NutritionException package_not_found
     */
    public function cancel(string $id): CarePackage
    {
        $package = $this->find($id);
        $package->update(['status' => PackageStatus::CANCELLED->value, 'next_recommended_visit_date' => null]);

        return $package->refresh();
    }

    /**
     * Consumes one visit of a package inside the transaction of the measurement that records it.
     *
     * @throws NutritionException package_not_found, package_closed, package_expired, package_exhausted, package_other_patient
     */
    public function consumeVisit(string $packageId, string $recordId, CarbonImmutable $visitAt, ?string $nextVisitDate): CarePackage
    {
        $package = CarePackage::query()->whereKey($packageId)->lockForUpdate()->first() ?? throw NutritionException::because('package_not_found', [], 404);

        if ((string) $package->nutrition_record_id !== $recordId) {
            throw NutritionException::because('package_other_patient');
        }

        if ($package->status !== PackageStatus::ACTIVE) {
            throw NutritionException::because('package_closed');
        }

        if ($package->validity_expires_at !== null && $package->validity_expires_at->endOfDay()->lt($visitAt)) {
            throw NutritionException::because('package_expired');
        }

        if ($package->remaining_visits_count < 1) {
            throw NutritionException::because('package_exhausted');
        }

        $used = $package->used_visits_count + 1;
        $remaining = $package->total_visits_count - $used;
        $next = $remaining > 0 ? ($nextVisitDate ?? $visitAt->addDays($package->follow_up_interval_days)->toDateString()) : null;

        $package->update([
            'used_visits_count' => $used,
            'remaining_visits_count' => $remaining,
            'next_recommended_visit_date' => $next,
            'status' => $remaining > 0 ? PackageStatus::ACTIVE->value : PackageStatus::COMPLETED->value,
        ]);

        return $package->refresh();
    }

    /**
     * Gives back a visit when the measurement that consumed it is deleted.
     */
    public function releaseVisit(string $packageId): void
    {
        $package = CarePackage::query()->whereKey($packageId)->lockForUpdate()->first();

        if ($package === null || $package->used_visits_count < 1 || $package->status === PackageStatus::CANCELLED) {
            return;
        }

        $package->update([
            'used_visits_count' => $package->used_visits_count - 1,
            'remaining_visits_count' => $package->remaining_visits_count + 1,
            'status' => PackageStatus::ACTIVE->value,
        ]);
    }

    /**
     * Sets the next appointment the reminders aim at.
     *
     * @throws NutritionException package_not_found, package_closed
     */
    public function scheduleNext(string $id, string $date): CarePackage
    {
        $package = $this->find($id);

        if ($package->status !== PackageStatus::ACTIVE) {
            throw NutritionException::because('package_closed');
        }

        $package->update(['next_recommended_visit_date' => $date]);

        return $package->refresh();
    }
}
