<?php

declare(strict_types=1);

namespace Modules\SolarOm\Application\Handlers;

use App\Models\Contact;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\SolarOm\Application\Services\SlaSettlementService;
use Modules\SolarOm\Domain\Enums\BillingSource;
use Modules\SolarOm\Exceptions\SolarOmException;
use Modules\SolarOm\Models\Campaign;
use Modules\SolarOm\Models\ComplianceSchedule;
use Modules\SolarOm\Models\OmInvoice;
use Modules\SolarOm\Models\PlantTwin;

/**
 * One-click billing of the O&M services. The invoicing module numbers and issues the document: a plant in Italy produces a
 * FatturaPA document (TD01, TD04 for the SLA penalty credit note), a plant in Switzerland a CHF invoice with the Swiss
 * QR-bill. Every source is invoiced once.
 */
final class BillingHandler
{
    public function __construct(
        private readonly InvoicingServiceInterface $invoicing,
        private readonly SlaSettlementService $sla,
    ) {}

    /**
     * @param  array<string, mixed>  $data  source, contact_id, source_id, from, to, months, amount
     * @return array{invoice_id: string, kind: string, amount: float, currency: string, source: string}
     *
     * @throws SolarOmException plant_not_found, customer_contact_required, already_invoiced, billing_amount_required, om_fee_not_configured,
     *                          sla_nothing_to_settle, sla_period_required, campaign_not_found, campaign_not_billable, schedule_not_found, schedule_not_completed
     */
    public function invoice(string $plantId, array $data, ?string $userId): array
    {
        $plant = PlantTwin::query()->find($plantId) ?? throw SolarOmException::because('plant_not_found', [], 404);
        $source = BillingSource::from((string) $data['source']);
        $contact = $this->contact((string) ($data['contact_id'] ?? $plant->customer_contact_id ?? ''));

        return DB::transaction(function () use ($plant, $source, $contact, $data, $userId): array {
            $kind = 'invoice';
            $sourceId = null;
            $from = null;
            $to = null;

            switch ($source) {
                case BillingSource::OmFee:
                    $months = max(1, (int) ($data['months'] ?? 1));
                    $amount = round((float) $plant->om_monthly_fee * $months, 2);

                    if ($amount <= 0.0) {
                        throw SolarOmException::because('om_fee_not_configured');
                    }

                    $to = isset($data['to']) ? CarbonImmutable::parse((string) $data['to']) : CarbonImmutable::today()->endOfMonth();
                    $from = $to->subMonthsNoOverflow($months)->addDay();
                    $description = __('solar_om.invoice.om_fee', ['plant' => $plant->code, 'from' => $from->toDateString(), 'to' => $to->toDateString()]);

                    break;
                case BillingSource::SlaSettlement:
                    if (empty($data['from']) || empty($data['to'])) {
                        throw SolarOmException::because('sla_period_required');
                    }

                    $from = CarbonImmutable::parse((string) $data['from']);
                    $to = CarbonImmutable::parse((string) $data['to']);
                    $settlement = $this->sla->forPeriod($plant, $from, $to);

                    if ($settlement['kind'] === 'none' || $settlement['amount'] <= 0.0) {
                        throw SolarOmException::because('sla_nothing_to_settle');
                    }

                    $kind = $settlement['kind'] === 'penalty' ? 'credit_note' : 'invoice';
                    $amount = $settlement['amount'];
                    $description = __('solar_om.invoice.sla_'.$settlement['kind'], ['plant' => $plant->code, 'from' => $from->toDateString(), 'to' => $to->toDateString(), 'availability' => (string) $settlement['availability_percent'], 'guaranteed' => (string) $settlement['guaranteed_percent']]);

                    break;
                case BillingSource::WashingCampaign:
                    $campaign = Campaign::query()->where('plant_id', $plant->id)->find((string) ($data['source_id'] ?? '')) ?? throw SolarOmException::because('campaign_not_found', [], 404);

                    if (! in_array($campaign->status, ['executed', 'certified'], true) || $campaign->invoice_id !== null || (float) $campaign->cost <= 0.0) {
                        throw SolarOmException::because('campaign_not_billable', ['status' => $campaign->status]);
                    }

                    $sourceId = (string) $campaign->id;
                    $amount = (float) $campaign->cost;
                    $description = __('solar_om.invoice.campaign', ['plant' => $plant->code, 'code' => $campaign->code, 'date' => (string) $campaign->executed_on?->toDateString()]);

                    break;
                case BillingSource::ComplianceService:
                    $schedule = ComplianceSchedule::query()->where('plant_id', $plant->id)->find((string) ($data['source_id'] ?? '')) ?? throw SolarOmException::because('schedule_not_found', [], 404);

                    if ($schedule->completed_on === null) {
                        throw SolarOmException::because('schedule_not_completed');
                    }

                    if (empty($data['amount']) || (float) $data['amount'] <= 0.0) {
                        throw SolarOmException::because('billing_amount_required');
                    }

                    $sourceId = (string) $schedule->id;
                    $amount = round((float) $data['amount'], 2);
                    $description = __('solar_om.invoice.compliance', ['plant' => $plant->code, 'type' => __('solar_om.compliance_type.'.$schedule->compliance_type), 'certificate' => (string) $schedule->certificate_number]);

                    break;
            }

            $duplicate = OmInvoice::query()->where('plant_id', $plant->id)->where('source_type', $source->value)
                ->when($sourceId !== null, static fn ($query) => $query->where('source_id', $sourceId))
                ->when($from !== null, static fn ($query) => $query->whereDate('period_from', $from->toDateString())->whereDate('period_to', $to?->toDateString()))
                ->exists();

            if ($duplicate) {
                throw SolarOmException::because('already_invoiced');
            }

            $jurisdiction = (string) $plant->country;
            $vatRate = $jurisdiction === 'CH' ? (float) config('solar_om.billing.ch_vat_rate') : (float) config('solar_om.billing.it_vat_rate');
            $invoice = $this->invoicing->createInvoice([
                'tenant_id' => (string) $plant->tenant_id,
                'contact_id' => (string) $contact->id,
                'invoice_type' => $kind === 'credit_note' ? 'credit_note' : 'standard',
                'document_type' => $kind === 'credit_note' ? 'TD04' : 'TD01',
                'date' => now()->toDateString(),
                'currency' => (string) $plant->currency,
                'jurisdiction' => $jurisdiction,
                'notes' => $plant->code,
                'created_by' => $userId,
            ], [[
                'description' => $description,
                'quantity' => 1,
                'unit_price' => $amount,
                'tax_rate' => $vatRate,
            ]]);

            OmInvoice::query()->create([
                'plant_id' => $plant->id,
                'source_type' => $source->value,
                'source_id' => $sourceId,
                'period_from' => $from?->toDateString(),
                'period_to' => $to?->toDateString(),
                'kind' => $kind,
                'amount' => $amount,
                'currency' => (string) $plant->currency,
                'jurisdiction' => $jurisdiction,
                'invoice_id' => (string) $invoice->id,
                'created_by' => $userId,
            ]);

            if (isset($campaign)) {
                $campaign->update(['invoice_id' => (string) $invoice->id]);
            }

            if (isset($schedule)) {
                $schedule->update(['invoice_id' => (string) $invoice->id]);
            }

            return ['invoice_id' => (string) $invoice->id, 'kind' => $kind, 'amount' => $amount, 'currency' => (string) $plant->currency, 'source' => $source->value];
        });
    }

    private function contact(string $contactId): Contact
    {
        if ($contactId === '') {
            throw SolarOmException::because('customer_contact_required');
        }

        return Contact::query()->find($contactId) ?? throw SolarOmException::because('customer_contact_required');
    }
}
