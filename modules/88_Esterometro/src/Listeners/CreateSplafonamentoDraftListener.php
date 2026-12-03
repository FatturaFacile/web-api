<?php

declare(strict_types=1);

namespace Modules\Esterometro\Listeners;

use Modules\Esterometro\Domain\Enums\SelfInvoiceDocumentType;
use Modules\Esterometro\Domain\Enums\SelfInvoiceStatus;
use Modules\Esterometro\Models\SelfInvoice;
use Modules\Esterometro\Services\SelfInvoiceGeneratorService;
use Modules\ItalianVat\Events\PlafondExceeded;
use Throwable;

/**
 * TD21 draft hook of the splafonamento: when the purchases without VAT exceed the plafond of the habitual exporter, a
 * draft self-invoice for the excess is prepared (the company on both sides, 22% VAT, never deductible), to be checked, sent
 * to SDI and paid by the regularization deadline. One draft per tenant and period: the period key is in the notes, so a new
 * evaluation of the same period finds it and creates nothing.
 */
final class CreateSplafonamentoDraftListener
{
    public function __construct(private readonly SelfInvoiceGeneratorService $generator) {}

    public function handle(PlafondExceeded $event): void
    {
        $marker = "plafond:{$event->mode}:{$event->periodKey}";

        $exists = SelfInvoice::query()
            ->where('tenant_id', $event->tenantId)
            ->where('document_type', SelfInvoiceDocumentType::TD21->value)
            ->where('status', '!=', SelfInvoiceStatus::Cancelled->value)
            ->where('notes', 'like', $marker.'%')
            ->exists();

        if ($exists) {
            return;
        }

        try {
            $this->generator->createManual($event->tenantId, null, [
                'document_type' => SelfInvoiceDocumentType::TD21->value,
                'integration_date' => $event->asOf,
                'operation_date' => $event->asOf,
                'notes' => $marker.' '.__('italian_vat.exporter_plafond.td21_note', [
                    'period' => $event->periodKey,
                    'used' => $event->used,
                    'plafond' => $event->plafond,
                ]),
                'lines' => [[
                    'description' => __('italian_vat.exporter_plafond.td21_note', ['period' => $event->periodKey, 'used' => $event->used, 'plafond' => $event->plafond]),
                    'quantity' => 1,
                    'unit_price_original' => (float) $event->excess,
                    'vat_rate' => 22,
                ]],
            ]);
        } catch (Throwable $exception) {
            // The alert reaches the users anyway; the draft can be created by hand from the self-invoice page.
            report($exception);
        }
    }
}
