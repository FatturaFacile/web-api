<?php

declare(strict_types=1);

namespace Database\Seeders;

use Modules\IndustrialEam\Domain\Enums\FailureCodeLevel;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Models\EamChecklistTemplate;
use Modules\IndustrialEam\Models\EamFailureCode;

/**
 * Global reference data of the industrial EAM (Mod 149): the ISO 14224 taxonomy (equipment classes, failure modes, failure mechanisms with their families and
 * failure causes) and the safety checklist templates (SUVA / EKAS and D.Lgs. 81/08 lockout / tagout, OMacch and Allegato VI inspections). The rows have no company
 * (visible to all, read-only); the texts are in the translation store (EAM.FC.*, EAM.TPL.*, seeded by EamTranslationsSeeder). The seeder is idempotent.
 */
final class EamReferenceSeeder extends GlobalDataSeeder
{
    /** @var list<string> */
    private const array EQUIPMENT = [
        'EQ-MACHTOOL', 'EQ-PACKAGING', 'EQ-CONVEYOR', 'EQ-PUMP', 'EQ-COMPRESSOR', 'EQ-MOTOR', 'EQ-HYDRAULIC', 'EQ-VESSEL', 'EQ-VALVE', 'EQ-CRANE', 'EQ-FORKLIFT', 'EQ-CONTROL',
    ];

    /** @var list<string> */
    private const array MODES = [
        'FM-BRD', 'FM-FTS', 'FM-STP', 'FM-UST', 'FM-SPO', 'FM-FTF', 'FM-LOO', 'FM-HIO', 'FM-ERO', 'FM-AIR', 'FM-PDE', 'FM-ELF', 'FM-INL', 'FM-PLU', 'FM-OHE', 'FM-VIB', 'FM-NOI',
        'FM-STD', 'FM-SER', 'FM-UNK',
    ];

    /** @var array<string, list<string>> family => mechanisms */
    private const array MECHANISMS = [
        'FMC-MECHANICAL' => ['FMC-LEAKAGE', 'FMC-VIBRATION', 'FMC-MISALIGNMENT', 'FMC-LOOSENESS', 'FMC-STICKING'],
        'FMC-MATERIAL' => ['FMC-CORROSION', 'FMC-EROSION', 'FMC-WEAR', 'FMC-FATIGUE', 'FMC-OVERHEATING'],
        'FMC-INSTRUMENTATION' => ['FMC-CONTROL', 'FMC-NOSIGNAL', 'FMC-FAULTYSIGNAL', 'FMC-SOFTWARE'],
        'FMC-ELECTRICAL' => ['FMC-SHORTCIRCUIT', 'FMC-OPENCIRCUIT', 'FMC-NOPOWER', 'FMC-EARTHFAULT'],
        'FMC-EXTERNAL' => ['FMC-BLOCKAGE', 'FMC-CONTAMINATION'],
    ];

    /** @var list<string> */
    private const array CAUSES = [
        'FCS-DESIGN', 'FCS-MANUFACTURING', 'FCS-INSTALLATION', 'FCS-AGEING', 'FCS-OPERATION', 'FCS-OVERLOAD', 'FCS-MAINTENANCE', 'FCS-LUBRICATION', 'FCS-MANAGEMENT',
        'FCS-EXTERNAL', 'FCS-UNKNOWN',
    ];

    /** @var list<array{0: string, 1: Jurisdiction, 2: string, 3: int}> */
    private const array TEMPLATES = [
        ['LOTO_CH_SUVA', Jurisdiction::ChSuva, 'loto', 8],
        ['LOTO_IT_DLGS81', Jurisdiction::ItDlgs81, 'loto', 8],
        ['INSP_CH_OMACCH', Jurisdiction::ChSuva, 'inspection', 6],
        ['INSP_IT_ALLEGATO_VI', Jurisdiction::ItDlgs81, 'inspection', 6],
    ];

    protected function seedGlobalData(): void
    {
        $sort = 0;

        foreach (self::EQUIPMENT as $code) {
            $this->code($code, FailureCodeLevel::EquipmentClass, null, ++$sort);
        }

        foreach (self::MODES as $code) {
            $this->code($code, FailureCodeLevel::FailureMode, null, ++$sort);
        }

        foreach (self::MECHANISMS as $family => $children) {
            $this->code($family, FailureCodeLevel::FailureMechanism, null, ++$sort);

            foreach ($children as $child) {
                $this->code($child, FailureCodeLevel::FailureMechanism, $family, ++$sort);
            }
        }

        foreach (self::CAUSES as $code) {
            $this->code($code, FailureCodeLevel::FailureCause, null, ++$sort);
        }

        foreach (self::TEMPLATES as [$code, $jurisdiction, $kind, $steps]) {
            EamChecklistTemplate::query()->updateOrCreate(
                ['tenant_id' => null, 'code' => $code],
                ['jurisdiction' => $jurisdiction, 'kind' => $kind, 'steps_count' => $steps, 'is_active' => true],
            );
        }
    }

    private function code(string $code, FailureCodeLevel $level, ?string $parent, int $sort): void
    {
        EamFailureCode::query()->updateOrCreate(
            ['tenant_id' => null, 'code' => $code],
            ['level' => $level, 'parent_code' => $parent, 'sort_order' => $sort, 'is_active' => true],
        );
    }
}
