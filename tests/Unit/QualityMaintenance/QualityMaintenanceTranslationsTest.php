<?php

declare(strict_types=1);

use Database\Seeders\Translations\QualityMaintenanceCatalogTranslations;
use Modules\QualityMaintenance\Models\ConditionReading;
use Modules\QualityMaintenance\Models\ConditionRule;
use Modules\QualityMaintenance\Models\EightDAction;
use Modules\QualityMaintenance\Models\EightDReport;
use Modules\QualityMaintenance\Models\Inspection;
use Modules\QualityMaintenance\Models\InspectionPlan;
use Modules\QualityMaintenance\Models\InspectionPlanItem;
use Modules\QualityMaintenance\Models\InspectionResult;
use Modules\QualityMaintenance\Models\NcrDetail;
use Modules\QualityMaintenance\Models\PlanExtension;
use Modules\QualityMaintenance\Models\PlantAssetProfile;
use Modules\QualityMaintenance\Models\WorkOrderDetail;
use Modules\QualityMaintenance\Services\InstrumentStatusService;

/**
 * The source text of the module, to find every translation key the code can emit.
 */
function qmcModuleSource(): string
{
    $source = '';
    $iterator = new RecursiveIteratorIterator(new RecursiveDirectoryIterator(base_path('modules/104_QualityMaintenance/src'), FilesystemIterator::SKIP_DOTS));

    foreach ($iterator as $file) {
        if ($file->isFile() && $file->getExtension() === 'php') {
            $source .= file_get_contents($file->getPathname())."\n";
        }
    }

    return $source;
}

test('every text of the module exists in the four locales with the same placeholders', function (): void {
    $placeholders = static function (string $text): array {
        preg_match_all('/\{([a-z_]+)\}/', $text, $matches);
        sort($matches[1]);

        return $matches[1];
    };

    $reference = QualityMaintenanceCatalogTranslations::all('it');

    expect($reference)->not->toBeEmpty();

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = QualityMaintenanceCatalogTranslations::all($locale);

        expect(array_keys($texts))->toBe(array_keys($reference));

        foreach ($texts as $key => $text) {
            expect(trim($text))->not->toBe('', "{$locale} {$key} is empty")
                ->and($placeholders($text))->toBe($placeholders($reference[$key]), "{$locale} {$key} has other placeholders than the Italian text");
        }
    }
});

test('an unsupported locale is refused', function (): void {
    expect(fn () => QualityMaintenanceCatalogTranslations::all('es'))->toThrow(InvalidArgumentException::class);
});

test('the module keys stay in the QMC namespace and never use the UI namespace of the frontend file', function (): void {
    foreach (array_keys(QualityMaintenanceCatalogTranslations::all('en')) as $key) {
        expect($key)->toStartWith('QMC.')->and($key)->not->toStartWith('QMC.UI.');
        expect(str_starts_with($key, 'QMC.MSG.') || str_starts_with($key, 'QMC.ERR.') || str_starts_with($key, 'QMC.ALERT.') || str_starts_with($key, 'QMC.V.'))->toBeTrue("{$key} is outside the backend namespaces");
    }
});

test('every message, error and alert key used by the module code is translated', function (): void {
    $source = qmcModuleSource();
    $texts = QualityMaintenanceCatalogTranslations::all('en');

    preg_match_all("/message\('([a-z_0-9]+)'\)/", $source, $messages);
    preg_match_all("/invalid\('[a-z_]+', '([a-z_0-9]+)'/", $source, $errors);
    preg_match_all("/\\\$this->text\('([a-z_0-9]+)'\)/", $source, $requestErrors);
    preg_match_all("/alert\('([a-z_]+)'/", $source, $alerts);

    expect($messages[1])->not->toBeEmpty()->and($errors[1])->not->toBeEmpty()->and($alerts[1])->not->toBeEmpty();

    foreach (array_unique($messages[1]) as $key) {
        expect($texts)->toHaveKey('QMC.MSG.'.$key);
    }

    foreach (array_unique([...$errors[1], ...$requestErrors[1]]) as $key) {
        // The discipline gate builds its key as eightd_d<n>_incomplete.
        if ($key === 'eightd_d') {
            continue;
        }

        expect($texts)->toHaveKey('QMC.ERR.'.$key);
    }

    foreach (range(1, 7) as $discipline) {
        expect($texts)->toHaveKey("QMC.ERR.eightd_d{$discipline}_incomplete");
    }

    foreach (array_unique($alerts[1]) as $key) {
        expect($texts)->toHaveKey('QMC.ALERT.'.$key);
    }
});

test('the placeholders given by the code are present in the texts', function (): void {
    $texts = QualityMaintenanceCatalogTranslations::all('it');

    $expected = [
        'eightd_actions_open' => ['count'], 'eightd_discipline_not_reached' => ['discipline', 'current'], 'eightd_action_type_discipline' => ['type', 'discipline'],
        'instrument_not_calibrated' => ['code', 'status'], 'mandatory_results_missing' => ['codes'], 'meter_lower' => ['current'], 'thresholds_incoherent' => ['direction'],
        'unknown_characteristic' => ['code'], 'wo_required_tasks_pending' => ['count', 'titles'], 'plan_not_active' => ['status'], 'plan_locked' => ['status'],
    ];

    foreach ($expected as $key => $names) {
        foreach ($names as $name) {
            expect($texts['QMC.ERR.'.$key])->toContain('{'.$name.'}');
        }
    }
});

test('every enumeration value of the API has a label in every locale', function (): void {
    $kinds = [
        'PLAN_STATUS' => InspectionPlan::Statuses, 'PLAN_SCOPE' => InspectionPlan::Scopes, 'SAMPLING_METHOD' => InspectionPlan::SamplingMethods,
        'INSPECTION_TYPE' => InspectionPlanItem::Types, 'SEVERITY' => InspectionPlanItem::Severities, 'INSPECTION_STATUS' => Inspection::Statuses,
        'REFERENCE_TYPE' => Inspection::ReferenceTypes, 'OUTCOME' => InspectionResult::Outcomes, 'QUALITATIVE_RESULT' => InspectionResult::QualitativeResults,
        'NCR_STATUS' => NcrDetail::ExtendedStatuses, 'DISPOSITION' => NcrDetail::Dispositions,
        'EIGHTD_ORIGIN' => EightDReport::Origins, 'EIGHTD_KIND' => EightDReport::Kinds, 'EIGHTD_STATUS' => EightDReport::Statuses,
        'EFFECTIVENESS' => ['effective', 'not_effective'], 'D7_ITEM_TYPE' => ['fmea', 'control_plan', 'sop', 'training', 'other'],
        'ACTION_TYPE' => EightDAction::Types, 'ACTION_STATUS' => EightDAction::Statuses, 'DISCIPLINE' => EightDReport::Disciplines,
        'CRITICALITY' => PlantAssetProfile::Criticalities, 'OPERATIONAL_STATUS' => PlantAssetProfile::OperationalStatuses, 'NODE_TYPE' => PlantAssetProfile::NodeTypes,
        'RECURRENCE_UNIT' => PlanExtension::RecurrenceUnits, 'STRATEGY' => PlanExtension::Strategies, 'TRIGGER_TYPE' => ['time', 'meter', 'time_or_meter'],
        'MAINTENANCE_TYPE' => ['preventive', 'predictive', 'condition_based', 'calibration', 'corrective', 'emergency', 'upgrade'],
        'DIRECTION' => ConditionRule::Directions, 'READING_STATUS' => ConditionReading::Statuses,
        'WO_KIND' => WorkOrderDetail::Kinds, 'WO_STATUS' => WorkOrderDetail::ExtendedStatuses, 'PRIORITY' => ['low', 'medium', 'high', 'critical'],
        'CALIBRATION_STATUS' => InstrumentStatusService::Statuses,
    ];

    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = QualityMaintenanceCatalogTranslations::all($locale);

        foreach ($kinds as $kind => $values) {
            foreach ($values as $value) {
                expect($texts)->toHaveKey("QMC.V.{$kind}.{$value}");
            }
        }
    }
});

test('the acronyms and standards of the quality domain are kept in every locale', function (): void {
    foreach (['it', 'en', 'de', 'fr'] as $locale) {
        $texts = QualityMaintenanceCatalogTranslations::all($locale);

        expect($texts['QMC.MSG.eight_d_opened'])->toContain('8D')
            ->and($texts['QMC.ERR.tolerance_limit_required'])->toContain('LSL')->toContain('USL')
            ->and($texts['QMC.V.SAMPLING_METHOD.aql'])->toContain('AQL')
            ->and($texts['QMC.ALERT.capa_overdue'])->toContain('CAPA');
    }
});
