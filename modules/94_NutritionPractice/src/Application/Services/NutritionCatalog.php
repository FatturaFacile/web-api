<?php

declare(strict_types=1);

namespace Modules\NutritionPractice\Application\Services;

use Modules\NutritionPractice\Domain\Enums\AdherenceStatus;
use Modules\NutritionPractice\Domain\Enums\BillingDocumentKind;
use Modules\NutritionPractice\Domain\Enums\BiologicalSex;
use Modules\NutritionPractice\Domain\Enums\BmiClass;
use Modules\NutritionPractice\Domain\Enums\FoodCategory;
use Modules\NutritionPractice\Domain\Enums\HydrationStatus;
use Modules\NutritionPractice\Domain\Enums\Jurisdiction;
use Modules\NutritionPractice\Domain\Enums\MealSlot;
use Modules\NutritionPractice\Domain\Enums\PackageStatus;
use Modules\NutritionPractice\Domain\Enums\PhysiologicalState;
use Modules\NutritionPractice\Domain\Enums\PlanStatus;
use Modules\NutritionPractice\Domain\Enums\PractitionerCategory;
use Modules\NutritionPractice\Domain\Enums\RecordStatus;
use Modules\NutritionPractice\Domain\Enums\ReminderChannel;
use Modules\NutritionPractice\Domain\Enums\RiskLevel;
use Modules\NutritionPractice\Domain\Enums\ServiceKind;
use Modules\NutritionPractice\Domain\Enums\TransmissionStatus;
use Modules\NutritionPractice\Domain\Enums\VisitType;

/**
 * Catalogues of the vertical (codes only: the labels come from the translation dictionary): the enumerations, the physical activity levels, the Swiss
 * cantons and the tariff 590 services, the fiscal reference rates of the practice.
 */
final class NutritionCatalog
{
    public function __construct(private readonly BillingService $billing) {}

    /**
     * @return array<string, mixed>
     */
    public function catalogs(): array
    {
        return [
            'practitioner_categories' => PractitionerCategory::values(),
            'biological_sexes' => BiologicalSex::values(),
            'physiological_states' => PhysiologicalState::values(),
            'record_statuses' => RecordStatus::values(),
            'visit_types' => VisitType::values(),
            'meal_slots' => MealSlot::values(),
            'plan_statuses' => PlanStatus::values(),
            'adherence_statuses' => AdherenceStatus::values(),
            'reminder_channels' => ReminderChannel::values(),
            'package_statuses' => PackageStatus::values(),
            'food_categories' => FoodCategory::values(),
            'jurisdictions' => Jurisdiction::values(),
            'service_kinds' => ServiceKind::values(),
            'transmission_statuses' => TransmissionStatus::values(),
            'bmi_classes' => BmiClass::values(),
            'risk_levels' => RiskLevel::values(),
            'hydration_statuses' => HydrationStatus::values(),
            'billing_document_kinds' => BillingDocumentKind::values(),
            'pal_levels' => (array) config('nutrition_practice.clinical.pal_levels'),
            'skinfold_sites' => ['triceps', 'biceps', 'subscapular', 'suprailiac', 'abdominal', 'thigh', 'calf', 'chest', 'midaxillary'],
            'cantons' => array_values((array) config('nutrition_practice.switzerland.cantons')),
            'tariff_590' => $this->billing->tariffCatalog(),
            'fiscal' => [
                'social_security' => (array) config('nutrition_practice.italy.social_security'),
                'vat_rate' => config('nutrition_practice.italy.vat_rate'),
                'stamp_duty' => config('nutrition_practice.italy.stamp_duty'),
                'healthcare_vat_nature' => config('nutrition_practice.italy.healthcare_vat_nature'),
                'default_tax_point_value' => config('nutrition_practice.switzerland.default_tax_point_value'),
            ],
        ];
    }
}
