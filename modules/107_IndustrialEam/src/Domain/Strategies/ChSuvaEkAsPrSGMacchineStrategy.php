<?php

declare(strict_types=1);

namespace Modules\IndustrialEam\Domain\Strategies;

use Modules\IndustrialEam\Domain\Enums\InspectionOutcome;
use Modules\IndustrialEam\Domain\Enums\Jurisdiction;
use Modules\IndustrialEam\Domain\ValueObjects\RegisterContext;

/**
 * Switzerland: SUVA and the Federal Coordination Commission for Occupational Safety (CFSL / EKAS, directive 6508 on the occupational physician and safety
 * specialist system), the Machinery Ordinance (OMacch / MaschV, SR 819.14), the Ordinance on the Prevention of Accidents (OPI / VUV, SR 832.30) and the
 * Ordinance 4 to the Labour Act (OLL 4 / ArGV 4). It requires the "Stop to danger" lockout / tagout checklist before an intervention and tracks the
 * periodic inspection of pressure equipment and of lifting equipment (cranes, forklifts). The intervals are reference values the company can override per
 * asset with an inspection schedule.
 */
final class ChSuvaEkAsPrSGMacchineStrategy extends AbstractSafetyStrategy
{
    public function jurisdiction(): Jurisdiction
    {
        return Jurisdiction::ChSuva;
    }

    public function regulationReference(): string
    {
        return 'SUVA / EKAS 6508 · OMacch (MaschV SR 819.14) · OPI (VUV SR 832.30)';
    }

    public function authorityBodies(): array
    {
        return ['SUVA', 'CFSL / EKAS', 'SVTI', 'SECO'];
    }

    public function lotoTemplateCode(): string
    {
        return 'LOTO_CH_SUVA';
    }

    public function inspectionTemplateCode(): string
    {
        return 'INSP_CH_OMACCH';
    }

    public function statutoryInspections(): array
    {
        return [
            'pressure_vessel' => ['interval_months' => 60, 'body' => 'SVTI', 'reference' => 'Druckgeräteverordnung (SR 930.114) · EKAS 6516 · recipienti a pressione'],
            'lifting_equipment' => ['interval_months' => 12, 'body' => 'SUVA', 'reference' => 'VUV Art. 32a · EKAS 6512 · apparecchi di sollevamento e gru'],
            'forklift' => ['interval_months' => 12, 'body' => 'SUVA', 'reference' => 'VUV Art. 32a · EKAS 6511 · carrelli elevatori'],
            'machine_safety' => ['interval_months' => 12, 'body' => 'SUVA', 'reference' => 'OMacch (MaschV SR 819.14) · VUV Art. 24 · sicurezza delle macchine'],
        ];
    }

    public function snapshot(RegisterContext $context, InspectionOutcome $outcome): array
    {
        return parent::snapshot($context, $outcome) + [
            'jurisdiction_rules' => [
                'stop_to_danger_checklist' => $this->lotoTemplateCode(),
                'machine_ordinance' => 'OMacch SR 819.14',
                'coordination_commission' => 'EKAS 6508',
            ],
        ];
    }
}
