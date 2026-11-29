<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Application\Services;

use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\NotaryVertical\Domain\Enums\BillingDocumentKind;
use Modules\NotaryVertical\Domain\Enums\Jurisdiction;
use Modules\NotaryVertical\Domain\Exceptions\NotaryException;
use Modules\NotaryVertical\Models\BillingDocument;
use Modules\NotaryVertical\Models\DeedDossier;

/**
 * Notarial quote (preventivo) and invoice (parcella) bridged to the invoicing engine (FatturaPA in Italy, QR-bill in Switzerland). The bill separates:
 *  1. the VAT-exempt anticipated expenses ex art. 15 D.P.R. 633/72 (registration, mortgage and cadastral taxes, stamp duty, mortgage fee, Tassa di
 *     Archivio): natura IVA N1, VAT rate 0;
 *  2. the taxable professional fee and the Cassa contribution with VAT (22 % IT, 8.1 % CH);
 *  3. the 20 % withholding tax (ritenuta d'acconto) when the client is a withholding agent (Italy).
 * A dossier has any number of quotes and one invoice.
 */
final class NotarialBillingService
{
    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly NotarialTaxCalculatorService $calculator,
        private readonly DossierQuoteInput $quoteInput,
        private readonly InvoicingServiceInterface $invoicing,
    ) {}

    /**
     * @throws NotaryException dossier_not_found
     */
    public function quote(string $dossierId, ?string $userId): BillingDocument
    {
        $dossier = $this->dossier($dossierId);
        $bill = $this->bill($dossier);

        return $this->store($dossier, BillingDocumentKind::QUOTE, $bill, null, $userId);
    }

    /**
     * @throws NotaryException dossier_not_found, dossier_not_stipulated, client_required, invoice_already_issued
     */
    public function invoice(string $dossierId, ?string $userId): BillingDocument
    {
        return DB::transaction(function () use ($dossierId, $userId): BillingDocument {
            $dossier = DeedDossier::query()->whereKey($dossierId)->lockForUpdate()->first() ?? throw NotaryException::because('dossier_not_found', [], 404);

            if (! $dossier->status->isStipulated()) {
                throw NotaryException::because('dossier_not_stipulated');
            }

            if ($dossier->client_contact_id === null) {
                throw NotaryException::because('client_required');
            }

            if (BillingDocument::query()->where('dossier_id', $dossier->id)->where('kind', BillingDocumentKind::INVOICE->value)->exists()) {
                throw NotaryException::because('invoice_already_issued');
            }

            $bill = $this->bill($dossier);
            $swiss = $dossier->jurisdiction === Jurisdiction::CH;
            $items = array_map(static fn (array $line): array => [
                'description' => $line['description'], 'quantity' => 1, 'unit_price' => $line['amount'], 'tax_rate' => $line['tax_rate'],
            ], $bill['lines']);

            $header = [
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'contact_id' => (string) $dossier->client_contact_id,
                'invoice_type' => 'standard',
                'document_type' => $swiss ? 'TD01' : 'TD06',
                'date' => now()->toDateString(),
                'currency' => $bill['currency'],
                'jurisdiction' => $dossier->jurisdiction->value,
                'notes' => $dossier->dossier_code,
                'created_by' => $userId,
            ];

            if (! $swiss) {
                $header['vat_nature'] = 'N1';

                if ($bill['withholding_cents'] > 0) {
                    $header += [
                        'withholding_tax_enabled' => true,
                        'withholding_tax_percent' => (float) config('notary_vertical.italy.withholding_rate'),
                        'withholding_tax_type' => 'RT01',
                        'withholding_tax_reason' => 'A',
                        'withholding_tax_base_percent' => 100,
                    ];
                }
            }

            $invoice = $this->invoicing->createInvoice($header, $items);

            return $this->store($dossier, BillingDocumentKind::INVOICE, $bill, (string) $invoice->id, $userId);
        });
    }

    /**
     * @throws NotaryException dossier_not_found
     */
    private function dossier(string $id): DeedDossier
    {
        return DeedDossier::query()->with(['assets'])->find($id) ?? throw NotaryException::because('dossier_not_found', [], 404);
    }

    /**
     * Lines and totals of the bill of a dossier.
     *
     * @return array{currency: string, lines: list<array{code: string, description: string, amount: float, tax_rate: float, vat_nature: string|null}>, anticipated_cents: int, taxable_cents: int, vat_cents: int, withholding_cents: int, gross_cents: int, payable_cents: int}
     */
    private function bill(DeedDossier $dossier): array
    {
        $quote = $this->calculator->quote($this->quoteInput->fromDossier($dossier));
        $cents = $quote['cents'];
        $lines = [];

        // The first-home repurchase credit reduces the registration tax line: an invoice line never carries a negative price.
        $credit = 0;

        foreach ($cents['anticipated'] as $line) {
            if ($line['code'] === 'first_home_credit') {
                $credit = -$line['cents'];
            }
        }

        foreach ($cents['anticipated'] as $line) {
            if ($line['code'] === 'first_home_credit') {
                continue;
            }

            $amount = $line['code'] === 'registration_tax' ? $line['cents'] - $credit : $line['cents'];
            $lines[] = ['code' => $line['code'], 'description' => __('notary_vertical.billing.'.$line['code']), 'amount' => $amount / 100, 'tax_rate' => 0.0, 'vat_nature' => 'N1'];
        }

        $lines[] = ['code' => 'professional_fee', 'description' => __('notary_vertical.billing.professional_fee'), 'amount' => $cents['fee'] / 100, 'tax_rate' => (float) $cents['vat_rate'], 'vat_nature' => null];

        if ($cents['cassa'] > 0) {
            $lines[] = ['code' => 'cassa_contribution', 'description' => __('notary_vertical.billing.cassa_contribution'), 'amount' => $cents['cassa'] / 100, 'tax_rate' => (float) $cents['vat_rate'], 'vat_nature' => null];
        }

        return [
            'currency' => (string) $quote['currency'],
            'lines' => $lines,
            'anticipated_cents' => (int) array_sum(array_column($cents['anticipated'], 'cents')),
            'taxable_cents' => $cents['fee'] + $cents['cassa'],
            'vat_cents' => $cents['vat'],
            'withholding_cents' => $cents['withholding'],
            'gross_cents' => $cents['gross'],
            'payable_cents' => $cents['payable'],
        ];
    }

    /**
     * @param  array{currency: string, lines: list<array<string, mixed>>, anticipated_cents: int, taxable_cents: int, vat_cents: int, withholding_cents: int, gross_cents: int, payable_cents: int}  $bill
     */
    private function store(DeedDossier $dossier, BillingDocumentKind $kind, array $bill, ?string $invoiceId, ?string $userId): BillingDocument
    {
        return BillingDocument::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'dossier_id' => (string) $dossier->id,
            'kind' => $kind->value,
            'channel' => $dossier->jurisdiction === Jurisdiction::CH ? 'qr_bill' : 'fatturapa',
            'invoice_id' => $invoiceId,
            'currency' => $bill['currency'],
            'anticipated_total' => $this->decimal($bill['anticipated_cents']),
            'taxable_total' => $this->decimal($bill['taxable_cents']),
            'vat_total' => $this->decimal($bill['vat_cents']),
            'withholding_total' => $this->decimal($bill['withholding_cents']),
            'gross_total' => $this->decimal($bill['gross_cents']),
            'payable_total' => $this->decimal($bill['payable_cents']),
            'lines' => $bill['lines'],
            'created_by' => $userId,
        ]);
    }

    private function decimal(int $cents): string
    {
        return ($cents < 0 ? '-' : '').intdiv(abs($cents), 100).'.'.str_pad((string) (abs($cents) % 100), 2, '0', STR_PAD_LEFT);
    }
}
