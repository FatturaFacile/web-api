<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Queries;

use Carbon\CarbonImmutable;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\PlanStatus;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;
use Modules\NutritionPractice\Domain\Enums\TransmissionStatus;
use Modules\NutritionPractice\Models\BillingDocument;
use Modules\NutritionPractice\Models\CarePackage;
use Modules\NutritionPractice\Models\FoodDiaryEntry;
use Modules\NutritionPractice\Models\MealPlan;
use Modules\NutritionPractice\Models\NutritionRecord;

/**
 * Read model of the practice dashboard: active patients, follow-ups due, unreviewed diary entries, packages about to expire or run out, published plans
 * and Sistema TS transmissions waiting.
 */
final class NutritionQueries
{
    /** Days ahead the follow-ups and the package expiries are listed. */
    private const int HORIZON_DAYS = 14;

    /**
     * @return array<string, mixed>
     */
    public function dashboard(?CarbonImmutable $today = null): array
    {
        $today ??= CarbonImmutable::today();
        $horizon = $today->addDays(self::HORIZON_DAYS);

        $followUps = CarePackage::query()->with('record:id,patient_name,record_code')
            ->where('status', PackageStatus::ACTIVE->value)
            ->whereNotNull('next_recommended_visit_date')
            ->whereDate('next_recommended_visit_date', '<=', $horizon->toDateString())
            ->orderBy('next_recommended_visit_date')
            ->limit(20)
            ->get();

        $expiring = CarePackage::query()->with('record:id,patient_name,record_code')
            ->where('status', PackageStatus::ACTIVE->value)
            ->where(static fn ($query) => $query
                ->where(static fn ($inner) => $inner->whereNotNull('validity_expires_at')->whereDate('validity_expires_at', '<=', $horizon->toDateString()))
                ->orWhere('remaining_visits_count', '<=', 1))
            ->orderBy('validity_expires_at')
            ->limit(20)
            ->get();

        return [
            'active_patients' => NutritionRecord::query()->where('status', RecordStatus::ACTIVE->value)->count(),
            'unreviewed_diary_entries' => FoodDiaryEntry::query()->whereNull('reviewed_at')->count(),
            'published_plans' => MealPlan::query()->where('status', PlanStatus::PUBLISHED->value)->count(),
            'active_packages' => CarePackage::query()->where('status', PackageStatus::ACTIVE->value)->count(),
            'pending_transmissions' => BillingDocument::query()->where('transmission_status', TransmissionStatus::PENDING->value)->count(),
            'follow_ups_due' => $followUps->map(static fn (CarePackage $package): array => [
                'package_id' => (string) $package->id,
                'record_id' => (string) $package->nutrition_record_id,
                'patient_name' => $package->record->patient_name,
                'next_recommended_visit_date' => $package->next_recommended_visit_date?->toDateString(),
                'overdue' => $package->next_recommended_visit_date !== null && $package->next_recommended_visit_date->lt($today),
                'remaining_visits' => $package->remaining_visits_count,
            ])->all(),
            'expiring_packages' => $expiring->map(static fn (CarePackage $package): array => [
                'package_id' => (string) $package->id,
                'record_id' => (string) $package->nutrition_record_id,
                'patient_name' => $package->record->patient_name,
                'name' => $package->name,
                'validity_expires_at' => $package->validity_expires_at?->toDateString(),
                'remaining_visits' => $package->remaining_visits_count,
                'total_visits' => $package->total_visits_count,
            ])->all(),
        ];
    }
}
