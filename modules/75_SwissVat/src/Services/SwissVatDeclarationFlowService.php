<?php

declare(strict_types=1);

namespace Modules\SwissVat\Services;

use Modules\SwissVat\Models\SwissVatReturn;
use Modules\SwissVat\Models\SwissVatXmlExport;

/**
 * Status of the multi-step declaration flow of a return: prepare (calculate) -> validate (quadratura and XSD) -> finalize (lock) -> export
 * (SuisseTax XML). Derived from the stored return and its export history; it never changes data.
 */
final class SwissVatDeclarationFlowService
{
    public const array Steps = ['prepare', 'validate', 'finalize', 'export'];

    public function __construct(private readonly SwissVatReturnWorkflowService $workflow) {}

    /**
     * @return array{return_id: string, period_label: string, form: string|null, status: string, current_step: string|null, next_action: string|null, steps: list<array{step: string, status: string, completed: bool}>}
     */
    public function status(string $tenantId, string $returnId): array
    {
        return $this->fromReturn($this->workflow->find($tenantId, $returnId), $this->workflow->listExports($tenantId, $returnId));
    }

    /**
     * The flow status of an already loaded return and its export history.
     *
     * @param  iterable<SwissVatXmlExport>  $exports
     * @return array{return_id: string, period_label: string, form: string|null, status: string, current_step: string|null, next_action: string|null, steps: list<array{step: string, status: string, completed: bool}>}
     */
    public function fromReturn(SwissVatReturn $vatReturn, iterable $exports): array
    {
        $validExport = false;

        foreach ($exports as $export) {
            $validExport = $validExport || ((bool) $export->xsd_valid && (bool) $export->quadratura_passed);
        }

        $done = [
            'prepare' => $vatReturn->status !== 'draft',
            'validate' => (bool) $vatReturn->quadratura_passed,
            'finalize' => $vatReturn->isLocked(),
            'export' => $validExport,
        ];

        $steps = [];
        $current = null;

        foreach (self::Steps as $step) {
            $state = $done[$step] ? 'completed' : ($current === null ? 'current' : 'pending');
            $current ??= $done[$step] ? null : $step;
            $steps[] = ['step' => $step, 'status' => $state, 'completed' => $done[$step]];
        }

        $form = $vatReturn->afc_boxes['form'] ?? null;

        return [
            'return_id' => (string) $vatReturn->id,
            'period_label' => (string) $vatReturn->period_label,
            'form' => is_string($form) ? $form : null,
            'status' => (string) $vatReturn->status,
            'current_step' => $current,
            'next_action' => $current === null ? null : $this->action($current, $vatReturn),
            'steps' => $steps,
        ];
    }

    private function action(string $step, SwissVatReturn $vatReturn): string
    {
        return match ($step) {
            'prepare' => 'calculate',
            'validate' => $vatReturn->quadratura_passed ? 'validate' : 'recalculate',
            'finalize' => 'finalize',
            default => 'export-xml',
        };
    }
}
