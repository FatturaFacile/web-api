<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Application\Services;

use BackedEnum;
use Modules\IndustrialEam\Domain\Enums\AssetStatus;
use Modules\IndustrialEam\Domain\Enums\CounterSource;
use Modules\IndustrialEam\Domain\Enums\CriticalityClass;
use Modules\IndustrialEam\Domain\Enums\HierarchyLevel;
use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\Enums\MaintenanceType;
use Modules\IndustrialEam\Domain\Enums\SpareHealth;
use Modules\IndustrialEam\Domain\Enums\TaxCreditProgram;
use Modules\IndustrialEam\Domain\Enums\TriggerType;
use Modules\IndustrialEam\Domain\Enums\WorkOrderPriority;
use Modules\IndustrialEam\Domain\Enums\WorkOrderStatus;
use Modules\IndustrialEam\Models\EamChecklistTemplate;
use Modules\IndustrialEam\Models\EamFailureCode;

/**
 * The catalogs served to the screens, all labelled from the translation store: the ISO 14224 taxonomy, the LOTO and inspection checklist templates of
 * SUVA / EKAS and D.Lgs. 81/08, the jurisdictions with their competent bodies and the enumerations.
 */
final class CatalogService
{
    /** @var array<string, class-string<BackedEnum>> */
    private const array ENUMS = [
        'assetStatus' => AssetStatus::class,
        'criticalityClass' => CriticalityClass::class,
        'hierarchyLevel' => HierarchyLevel::class,
        'triggerType' => TriggerType::class,
        'maintenanceType' => MaintenanceType::class,
        'priority' => WorkOrderPriority::class,
        'workOrderStatus' => WorkOrderStatus::class,
        'jurisdiction' => Jurisdiction::class,
        'outcome' => InspectionOutcome::class,
        'taxCreditProgram' => TaxCreditProgram::class,
        'counterSource' => CounterSource::class,
        'spareHealth' => SpareHealth::class,
    ];

    private const array ENUM_KEYS = [
        'assetStatus' => 'ASSET_STATUS', 'criticalityClass' => 'CRITICALITY', 'hierarchyLevel' => 'HIERARCHY_LEVEL', 'triggerType' => 'TRIGGER_TYPE',
        'maintenanceType' => 'MAINTENANCE_TYPE', 'priority' => 'PRIORITY', 'workOrderStatus' => 'WO_STATUS', 'jurisdiction' => 'JURISDICTION',
        'outcome' => 'OUTCOME', 'taxCreditProgram' => 'TAX_CREDIT', 'counterSource' => 'COUNTER_SOURCE', 'spareHealth' => 'SPARE_HEALTH',
    ];

    public function __construct(private readonly EamDictionary $dictionary, private readonly StrategyResolver $strategies) {}

    /**
     * @return array<string, mixed>
     */
    public function all(?string $locale): array
    {
        return [
            'failure_codes' => $this->failureCodes($locale),
            'checklist_templates' => $this->templates($locale),
            'jurisdictions' => $this->jurisdictions($locale),
            'enums' => $this->enums($locale),
        ];
    }

    /**
     * @return list<array{code: string, level: string, parent_code: string|null, label: string, description: string|null}>
     */
    public function failureCodes(?string $locale): array
    {
        $texts = $this->dictionary->texts($locale);

        return EamFailureCode::query()->where('is_active', true)->orderBy('sort_order')->orderBy('code')->get()
            ->map(static fn (EamFailureCode $code): array => [
                'code' => $code->code,
                'level' => $code->level->value,
                'parent_code' => $code->parent_code,
                'label' => $texts['EAM.FC.'.$code->code] ?? $code->code,
                'description' => $texts['EAM.FCD.'.$code->code] ?? null,
            ])
            ->all();
    }

    public function failureCodeExists(string $code): bool
    {
        return EamFailureCode::query()->where('code', $code)->where('is_active', true)->exists();
    }

    /**
     * @return list<array{code: string, jurisdiction: string, kind: string, title: string, steps: list<array{step: int, text: string}>}>
     */
    public function templates(?string $locale): array
    {
        $texts = $this->dictionary->texts($locale);

        return EamChecklistTemplate::query()->where('is_active', true)->orderBy('code')->get()
            ->map(fn (EamChecklistTemplate $template): array => [
                'code' => $template->code,
                'jurisdiction' => $template->jurisdiction->value,
                'kind' => $template->kind,
                'title' => $texts['EAM.TPL.'.$template->code.'.TITLE'] ?? $template->code,
                'steps' => $this->stepsOf($template, $texts),
            ])
            ->all();
    }

    /**
     * The steps of a template in the language (empty when the template does not exist).
     *
     * @return list<array{step: int, text: string}>
     */
    public function templateSteps(string $code, ?string $locale): array
    {
        $template = EamChecklistTemplate::query()->where('code', $code)->first();

        return $template instanceof EamChecklistTemplate ? $this->stepsOf($template, $this->dictionary->texts($locale)) : [];
    }

    /**
     * @return list<array{code: string, label: string, regulation: string, authority_bodies: list<string>}>
     */
    public function jurisdictions(?string $locale): array
    {
        $texts = $this->dictionary->texts($locale);
        $list = [];

        foreach ($this->strategies->all() as $strategy) {
            $code = $strategy->jurisdiction()->value;
            $list[] = [
                'code' => $code,
                'label' => $texts['EAM.ENUM.JURISDICTION.'.$code] ?? $code,
                'regulation' => $strategy->regulationReference(),
                'authority_bodies' => $strategy->authorityBodies(),
            ];
        }

        return $list;
    }

    /**
     * @return array<string, list<array{value: string, label: string}>>
     */
    public function enums(?string $locale): array
    {
        $texts = $this->dictionary->texts($locale);
        $result = [];

        foreach (self::ENUMS as $name => $class) {
            $result[$name] = array_map(
                static fn (BackedEnum $case): array => ['value' => (string) $case->value, 'label' => $texts['EAM.ENUM.'.self::ENUM_KEYS[$name].'.'.$case->value] ?? (string) $case->value],
                $class::cases(),
            );
        }

        return $result;
    }

    /**
     * @param  array<string, string>  $texts
     * @return list<array{step: int, text: string}>
     */
    private function stepsOf(EamChecklistTemplate $template, array $texts): array
    {
        $steps = [];

        for ($number = 1; $number <= $template->steps_count; $number++) {
            $steps[] = ['step' => $number, 'text' => $texts['EAM.TPL.'.$template->code.'.S'.$number] ?? $template->code.'.S'.$number];
        }

        return $steps;
    }
}
