<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Enums\InvoiceStatus;
use Illuminate\Support\Collection;
use Modules\Invoicing\Models\SalesDeliveryNote;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Services\PackagingWeightCalculator;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDocumentNotice;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * What the packaging module says about a delivery note (the contributions its goods would carry, its returnable containers, the containers its packaging
 * specifications suggest) and about a sales invoice (the booked contributions, deposit lines and legal notices).
 */
final class DocumentPackagingService
{
    public function __construct(
        private readonly ContributionCalculator $calculator,
        private readonly PackagingProfileLoader $profiles,
        private readonly PackagingWeightCalculator $weights,
        private readonly PackagingDictionary $dictionary,
        private readonly ComplianceStrategyResolver $strategies,
    ) {}

    /**
     * @return array{note: SalesDeliveryNote, country: string, contributions: list<array<string, mixed>>, display_mode: string, notices: list<array<string, mixed>>, returnables: Collection<int, ReturnablePackagingLedgerEntry>}
     */
    public function deliveryNote(string $id): array
    {
        $note = SalesDeliveryNote::query()->with('items')->find($id) ?? throw PackagingComplianceException::because('document_not_found', [], 404);
        $locale = $this->dictionary->requestLocale();
        $computed = $this->calculator->compute($note->date->toDateString(), (string) ($note->currency ?? $this->defaultCurrency()), (string) $note->contact_id, $this->noteItems($note));

        $contributions = [];
        $notices = [];
        $display = 'ITEMIZED';

        if ($computed !== null) {
            $display = $computed['result']->displayMode->value;
            $contributions = array_map(fn ($line): array => $this->contributionPayload($line->scheme->value, $line->tariffCode, $line->material, $line->weightKg, $line->units, $line->ratePerKg, $line->ratePerUnit, $line->grossAmount, $line->exemptAmount, $line->netAmount, $line->exemptionPercentage, $display, $line->currency), $computed['result']->contributions);
            $notices = array_map(fn ($notice): array => ['code' => $notice->code, 'text' => $this->dictionary->text($locale, 'PKG.NOTICE.'.$notice->code, $notice->params)], $computed['result']->notices);
        }

        $returnables = ReturnablePackagingLedgerEntry::query()
            ->where('document_type', 'delivery_note')
            ->where('document_id', $id)
            ->with(['partner', 'containerTypeModel'])
            ->orderBy('created_at')
            ->get();

        return [
            'note' => $note,
            'country' => $this->strategies->countryOf(),
            'contributions' => $contributions,
            'display_mode' => $display,
            'notices' => $notices,
            'returnables' => $returnables,
        ];
    }

    /**
     * The returnable containers the packaging specifications of the goods of a delivery note call for (whole containers).
     *
     * @return list<array{container_type_id: string, code: string, name: string, suggested_quantity: float}>
     */
    public function suggestions(string $id): array
    {
        $note = SalesDeliveryNote::query()->with('items')->find($id) ?? throw PackagingComplianceException::because('document_not_found', [], 404);
        $profiles = $this->profiles->forProducts($note->items->pluck('product_id')->filter()->map(static fn ($value): string => (string) $value)->all());
        $totals = [];

        foreach ($note->items as $item) {
            $profile = $profiles[(string) $item->product_id] ?? null;

            if ($profile === null) {
                continue;
            }

            foreach ($this->weights->breakdown($profile, Dec::of((string) $item->quantity)) as $level) {
                if ($level->spec->containerTypeId !== null && Dec::isPositive($level->packages)) {
                    $totals[$level->spec->containerTypeId] = Dec::add($totals[$level->spec->containerTypeId] ?? '0', $level->packages);
                }
            }
        }

        $types = ReturnableContainerType::query()->whereIn('id', array_keys($totals))->get()->keyBy('id');
        $suggestions = [];

        foreach ($totals as $typeId => $quantity) {
            $type = $types->get($typeId);

            if ($type !== null && $type->is_active) {
                $suggestions[] = ['container_type_id' => (string) $typeId, 'code' => $type->code, 'name' => $type->name, 'suggested_quantity' => (float) $quantity];
            }
        }

        return $suggestions;
    }

    /**
     * @return array<string, mixed>
     */
    public function invoice(string $id): array
    {
        $invoice = SalesInvoice::query()->find($id) ?? throw PackagingComplianceException::because('invoice_not_found', [], 404);
        $entries = EnvironmentalContributionEntry::query()->where('document_type', 'invoice')->where('document_id', $id)->orderBy('scheme')->orderBy('tariff_code')->get();
        $deposits = SalesInvoiceItem::query()->where('invoice_id', $id)->where('environmental_line', 'like', 'DEPOSIT:%')->get();
        $regime = $this->strategies->forTenant()?->depositRegime()->value;

        $net = '0';
        $gross = '0';
        $exempt = '0';

        foreach ($entries as $entry) {
            $net = Dec::add($net, (string) $entry->net_amount);
            $gross = Dec::add($gross, (string) $entry->gross_amount);
            $exempt = Dec::add($exempt, (string) $entry->exempt_amount);
        }

        $depositTotal = $deposits->reduce(static fn (string $sum, SalesInvoiceItem $item): string => Dec::add($sum, (string) $item->line_total), '0');

        return [
            'document_id' => $id,
            'document_type' => 'invoice',
            'status' => (string) $invoice->status,
            'can_recalculate' => $invoice->status === InvoiceStatus::Draft->value && ! in_array($invoice->invoice_type, ['proforma', 'credit_note'], true),
            'country' => $this->strategies->countryOf(),
            'contributions' => $entries->map(fn (EnvironmentalContributionEntry $entry): array => $this->contributionPayload(
                $entry->scheme, $entry->tariff_code, $entry->material, (string) $entry->weight_kg, (string) $entry->units,
                $entry->rate_per_kg === null ? null : (string) $entry->rate_per_kg, $entry->rate_per_unit === null ? null : (string) $entry->rate_per_unit,
                (string) $entry->gross_amount, (string) $entry->exempt_amount, (string) $entry->net_amount, (string) $entry->exemption_percentage, $entry->display_mode, $entry->currency,
            ))->values()->all(),
            'deposit_lines' => $deposits->map(static fn (SalesInvoiceItem $item): array => [
                'item_id' => (string) $item->id,
                'description' => $item->description,
                'quantity' => (float) $item->quantity,
                'unit_price' => (float) $item->unit_price,
                'line_total' => (float) $item->line_total,
                'natura' => $item->natura,
                'regime' => $regime,
                'container_type_id' => substr((string) $item->environmental_line, strlen('DEPOSIT:')),
            ])->values()->all(),
            'notices' => EnvironmentalDocumentNotice::query()->where('document_type', 'invoice')->where('document_id', $id)->get()
                ->map(static fn (EnvironmentalDocumentNotice $notice): array => ['code' => null, 'text' => $notice->notice_text])->values()->all(),
            'totals' => [
                'contribution_net' => (float) $net,
                'contribution_gross' => (float) $gross,
                'contribution_exempt' => (float) $exempt,
                'deposit_total' => (float) $depositTotal,
            ],
        ];
    }

    /**
     * @return list<array<string, mixed>>
     */
    private function noteItems(SalesDeliveryNote $note): array
    {
        return $note->items->map(static fn ($item): array => [
            'product_id' => $item->product_id,
            'quantity' => (string) $item->quantity,
            'tax_rate' => (string) ($item->tax_rate ?? '0'),
        ])->all();
    }

    private function defaultCurrency(): string
    {
        return $this->strategies->countryOf() === 'CH' ? 'CHF' : 'EUR';
    }

    /**
     * @return array<string, mixed>
     */
    private function contributionPayload(string $scheme, string $code, ?string $material, string $weight, string $units, ?string $ratePerKg, ?string $ratePerUnit, string $gross, string $exempt, string $net, string $percentage, string $display, string $currency): array
    {
        return [
            'scheme' => $scheme,
            'tariff_code' => $code,
            'material' => $material,
            'weight_kg' => (float) $weight,
            'units' => (float) $units,
            'rate_per_kg' => $ratePerKg === null ? null : (float) $ratePerKg,
            'rate_per_unit' => $ratePerUnit === null ? null : (float) $ratePerUnit,
            'gross_amount' => (float) $gross,
            'exempt_amount' => (float) $exempt,
            'net_amount' => (float) $net,
            'exemption_percentage' => (float) $percentage,
            'display_mode' => $display,
            'currency' => $currency,
        ];
    }
}
