<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Services;

use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistPhase;
use Modules\OutpatientSurgeryClinic\Domain\Enums\ChecklistStatus;
use Modules\OutpatientSurgeryClinic\Models\SurgicalProcedure;
use Modules\OutpatientSurgeryClinic\Models\WhoChecklistTemplateItem;
use Modules\OutpatientSurgeryClinic\Models\WhoSafetyChecklist;

/**
 * The WHO checklist templates (the company rows of a phase replace the global ones) and the instantiation of the three phase checklists of a procedure.
 */
final class ChecklistTemplates
{
    /**
     * @return list<array{key: string, mandatory: bool, checked: bool, note: string|null}>
     */
    public function itemsFor(ChecklistPhase $phase): array
    {
        $rows = WhoChecklistTemplateItem::query()->where('phase', $phase->value)->orderBy('sort_order')->get();
        $own = $rows->whereNotNull('tenant_id');
        $rows = $own->isNotEmpty() ? $own : $rows;

        return $rows->map(static fn (WhoChecklistTemplateItem $item): array => [
            'key' => $item->item_key,
            'mandatory' => $item->is_mandatory,
            'checked' => false,
            'note' => null,
        ])->values()->all();
    }

    public function instantiate(SurgicalProcedure $procedure): void
    {
        foreach (ChecklistPhase::cases() as $phase) {
            WhoSafetyChecklist::query()->create([
                'tenant_id' => $procedure->tenant_id,
                'surgical_procedure_id' => $procedure->id,
                'phase' => $phase->value,
                'items' => $this->itemsFor($phase),
                'status' => ChecklistStatus::OPEN->value,
            ]);
        }
    }
}
