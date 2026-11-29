<?php

declare(strict_types=1);

namespace Modules\EquineVertical\Application\Handlers;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\EquineVertical\Application\Commands\GenerateSyndicateSplitInvoicesForHorseCommand;
use Modules\EquineVertical\Application\Services\ExpenseRecorder;
use Modules\EquineVertical\Application\Services\SyndicateBillingPlanner;
use Modules\EquineVertical\Domain\Enums\ExpenseSource;
use Modules\EquineVertical\Domain\Enums\InvoiceChannel;
use Modules\EquineVertical\Domain\Exceptions\EquineException;
use Modules\EquineVertical\Events\SyndicateInvoicesGenerated;
use Modules\EquineVertical\Models\BillableExpense;
use Modules\EquineVertical\Models\CoOwnershipShare;
use Modules\EquineVertical\Models\InvoiceBatch;
use Modules\EquineVertical\Models\PatientDossier;
use Modules\EquineVertical\Models\SyndicateInvoice;
use Modules\HealthExpenses\Models\HealthExpense;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;

/**
 * Syndicate split billing: every unbilled expense of a horse in the period (boarding, visits, medications, farrier, reproduction) is divided between the
 * co-owners by their shares and one invoice per owner goes through the invoicing pipeline (FatturaPA in Italy, QR-bill in Switzerland). The veterinary
 * share of an Italian private individual is also registered for the Sistema TS health expense transmission.
 */
final class BillingHandler
{
    /** Sources that are veterinary expenses for the Sistema TS. */
    private const array HEALTH_SOURCES = [ExpenseSource::VETERINARY, ExpenseSource::MEDICATION];

    public function __construct(
        private readonly TenantContext $tenantContext,
        private readonly InvoicingServiceInterface $invoicing,
        private readonly SyndicateBillingPlanner $planner,
        private readonly ExpenseRecorder $expenses,
    ) {}

    /**
     * @param  array{dossier_id: string, source: string, description: string, expense_date: string, amount_net: float|int|string, vat_rate?: float|int|string|null}  $data
     *
     * @throws EquineException dossier_not_found
     */
    public function addExpense(array $data): BillableExpense
    {
        $dossier = PatientDossier::query()->find($data['dossier_id']) ?? throw EquineException::because('dossier_not_found', [], 404);

        return $this->expenses->record(
            $dossier,
            ExpenseSource::from($data['source']),
            $data['description'],
            $data['expense_date'],
            (float) $data['amount_net'],
            isset($data['vat_rate']) ? (float) $data['vat_rate'] : null,
        ) ?? throw EquineException::because('invalid_amount');
    }

    /**
     * @return array{batch_id: string, invoices: list<array<string, mixed>>}
     *
     * @throws EquineException dossier_not_found, shares_must_total_100, no_unbilled_expenses, invalid_period
     */
    public function generate(GenerateSyndicateSplitInvoicesForHorseCommand $command): array
    {
        if ($command->to < $command->from) {
            throw EquineException::because('invalid_period');
        }

        return DB::transaction(function () use ($command): array {
            $dossier = PatientDossier::query()->whereKey($command->dossierId)->lockForUpdate()->first() ?? throw EquineException::because('dossier_not_found', [], 404);
            $plan = $this->planner->plan($dossier, $command->from, $command->to, true);

            if ($plan['expenses']->isEmpty()) {
                throw EquineException::because('no_unbilled_expenses');
            }

            $batch = InvoiceBatch::query()->create([
                'tenant_id' => (string) $this->tenantContext->getTenantId(),
                'dossier_id' => (string) $dossier->id,
                'period_from' => $command->from,
                'period_to' => $command->to,
                'jurisdiction' => $dossier->jurisdiction,
                'created_by' => $command->userId,
            ]);

            $invoices = [];

            foreach ($plan['shares'] as $share) {
                $invoices[] = $this->invoiceOwner($share, $batch, $plan, $command->userId);
            }

            BillableExpense::query()->whereIn('id', $plan['expenses']->modelKeys())->update(['batch_id' => $batch->id, 'billed_at' => now()]);

            event(new SyndicateInvoicesGenerated((string) $batch->id, (string) $dossier->id, array_values(array_filter(array_column($invoices, 'invoice_id')))));

            return ['batch_id' => (string) $batch->id, 'invoices' => $invoices];
        });
    }

    /**
     * @param  array<string, mixed>  $plan
     * @return array<string, mixed>
     */
    private function invoiceOwner(CoOwnershipShare $share, InvoiceBatch $batch, array $plan, ?string $userId): array
    {
        /** @var PatientDossier $dossier */
        $dossier = $plan['dossier'];
        $ownerId = (string) $share->owner_customer_id;
        $contact = $share->owner ?? Contact::query()->find($ownerId) ?? throw EquineException::because('owner_contact_missing', ['owner' => $ownerId]);
        $jurisdiction = $dossier->jurisdiction;
        $items = [];
        $healthNetCents = 0;
        $healthVatCents = 0;

        foreach ($plan['expenses'] as $expense) {
            $part = $plan['split']['lines'][(string) $expense->id][$ownerId];

            if ($part['net_cents'] === 0 && $part['vat_cents'] === 0) {
                continue;
            }

            $items[] = [
                'description' => $dossier->name.' — '.$expense->description.' ('.number_format((float) $share->ownership_percentage, 2, '.', '').'%)',
                'quantity' => 1,
                'unit_price' => round($part['net_cents'] / 100, 2),
                'tax_rate' => (float) $expense->vat_rate,
            ];

            if (in_array($expense->source, self::HEALTH_SOURCES, true)) {
                $healthNetCents += $part['net_cents'];
                $healthVatCents += $part['vat_cents'];
            }
        }

        $totals = $plan['split']['owners'][$ownerId];
        $invoice = $this->invoicing->createInvoice([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'contact_id' => $ownerId,
            'invoice_type' => 'standard',
            'document_type' => 'TD01',
            'date' => now()->toDateString(),
            'currency' => $jurisdiction === 'CH' ? 'CHF' : 'EUR',
            'jurisdiction' => $jurisdiction,
            'notes' => $dossier->name.' '.$batch->period_from->toDateString().' / '.$batch->period_to->toDateString(),
            'created_by' => $userId,
        ], $items);

        $healthFlag = $this->registerHealthExpense($contact, $invoice->id, (string) $invoice->invoice_number, $jurisdiction, $healthNetCents, $healthVatCents);

        SyndicateInvoice::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'batch_id' => (string) $batch->id,
            'owner_customer_id' => $ownerId,
            'invoice_id' => (string) $invoice->id,
            'channel' => ($jurisdiction === 'CH' ? InvoiceChannel::QR_BILL : InvoiceChannel::FATTURAPA)->value,
            'health_expense_flag' => $healthFlag,
            'share_percentage' => number_format((float) $share->ownership_percentage, 4, '.', ''),
            'net' => round($totals['net_cents'] / 100, 2),
            'vat' => round($totals['vat_cents'] / 100, 2),
            'gross' => round($totals['gross_cents'] / 100, 2),
        ]);

        return [
            'owner_customer_id' => $ownerId,
            'owner_name' => $this->planner->ownerName($contact),
            'invoice_id' => (string) $invoice->id,
            'channel' => ($jurisdiction === 'CH' ? InvoiceChannel::QR_BILL : InvoiceChannel::FATTURAPA)->value,
            'health_expense_flag' => $healthFlag,
            'net' => number_format($totals['net_cents'] / 100, 2, '.', ''),
            'vat' => number_format($totals['vat_cents'] / 100, 2, '.', ''),
            'gross' => number_format($totals['gross_cents'] / 100, 2, '.', ''),
        ];
    }

    /**
     * Sistema TS: the veterinary share billed to an Italian private individual (fiscal code, no VAT number) becomes a health expense row.
     * The payment date is the invoice date until the payment is registered.
     */
    private function registerHealthExpense(Contact $contact, string $invoiceId, string $number, string $jurisdiction, int $netCents, int $vatCents): bool
    {
        $private = trim((string) $contact->vat_number) === '' && trim((string) $contact->fiscal_code) !== '';

        if ($jurisdiction !== 'IT' || ! $private || $netCents + $vatCents <= 0) {
            return false;
        }

        HealthExpense::query()->create([
            'tenant_id' => (string) $this->tenantContext->getTenantId(),
            'document_type' => 'sales_invoice',
            'document_id' => $invoiceId,
            'document_kind' => (string) config('equine_vertical.billing.health_expense_document_kind'),
            'document_number' => mb_substr($number, 0, 40),
            'issue_date' => now()->toDateString(),
            'payment_date' => now()->toDateString(),
            'expense_type' => (string) config('equine_vertical.billing.health_expense_type'),
            'amount' => round(($netCents + $vatCents) / 100, 2),
            'tax_rate' => $netCents > 0 ? round($vatCents / $netCents * 100, 2) : null,
            'patient_fiscal_code' => $contact->fiscal_code,
            'payment_traceable' => false,
        ]);

        return true;
    }
}
