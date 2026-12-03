<?php

declare(strict_types=1);

namespace Modules\OutpatientSurgeryClinic\Application\Handlers;

use Modules\Invoicing\Models\SalesInvoice;
use Modules\OutpatientSurgeryClinic\Application\Commands\ReconcileFeesCommand;
use Modules\OutpatientSurgeryClinic\Domain\Services\FeeSplitCalculator;
use Modules\OutpatientSurgeryClinic\Models\ClinicInsuranceClaim;
use Modules\OutpatientSurgeryClinic\Models\DoctorFeeSplit;

/**
 * Payment reconciliation of the accrued fees: the collected fraction of the invoices of the episode (the invoice of every claim, insurer and patient)
 * backs the same fraction of every share. A share is payable only for what was actually collected (incasso effettivo), never for what is merely invoiced.
 */
final class ReconcileFeesHandler
{
    public function __construct(private readonly FeeSplitCalculator $calculator) {}

    /**
     * Reconciles one procedure, or every procedure with an open share when none is given.
     *
     * @return int number of shares whose collected amount or status changed
     */
    public function handle(ReconcileFeesCommand $command): int
    {
        $query = DoctorFeeSplit::query()->where('status', '!=', 'settled');

        if ($command->procedureId !== null) {
            $query->where('surgical_procedure_id', $command->procedureId);
        }

        $changed = 0;
        $cache = [];

        foreach ($query->get() as $split) {
            $procedureId = (string) $split->surgical_procedure_id;
            $cache[$procedureId] ??= $this->collected($procedureId);
            [$gross, $paid] = $cache[$procedureId];

            $accrued = (int) round((float) $split->accrued_amount * 100);
            $collected = $this->calculator->collectedCents($accrued, $gross, $paid);
            $settled = (int) round((float) $split->settled_amount * 100);
            $status = $this->calculator->status($accrued, $collected, $settled);

            if ((int) round((float) $split->collected_amount * 100) !== $collected || $split->status !== $status) {
                $split->update(['collected_amount' => $collected / 100, 'status' => $status->value]);
                $changed++;
            }
        }

        return $changed;
    }

    /**
     * @return array{0: int, 1: int} billed and collected cents of the invoices of the episode
     */
    private function collected(string $procedureId): array
    {
        $invoiceIds = ClinicInsuranceClaim::query()->where('surgical_procedure_id', $procedureId)->whereNotNull('invoice_id')->pluck('invoice_id')->all();

        if ($invoiceIds === []) {
            return [0, 0];
        }

        $invoices = SalesInvoice::query()->whereKey($invoiceIds)->get(['id', 'total_gross', 'total_paid']);

        return [
            (int) round($invoices->sum(static fn (SalesInvoice $invoice): float => (float) $invoice->total_gross) * 100),
            (int) round($invoices->sum(static fn (SalesInvoice $invoice): float => (float) $invoice->total_paid) * 100),
        ];
    }
}
