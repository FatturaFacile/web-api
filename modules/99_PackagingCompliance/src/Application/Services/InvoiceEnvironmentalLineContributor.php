<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Contracts\DocumentEnvironmentalLineContributor;
use App\Models\Contact;
use Illuminate\Support\Collection;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\Invoicing\Models\SalesInvoiceItem;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\Enums\MovementType;
use Modules\PackagingCompliance\Domain\Support\Dec;
use Modules\PackagingCompliance\Domain\ValueObjects\ContributionLine;
use Modules\PackagingCompliance\Models\EnvironmentalContributionEntry;
use Modules\PackagingCompliance\Models\EnvironmentalDocumentNotice;
use Modules\PackagingCompliance\Models\ReturnableContainerType;
use Modules\PackagingCompliance\Models\ReturnablePackagingLedgerEntry;

/**
 * Supplies the sales invoicing with the environmental lines of a new document: the packaging contributions of the products (CONAI, SWICO / SENS / INOBAT /
 * VetroSwiss), the deposits of the returnable containers delivered with the delivery note it bills and the legal notices; then books them (entries for the
 * periodic declarations, deposits linked to the invoice, the notice text added to the document).
 */
final class InvoiceEnvironmentalLineContributor implements DocumentEnvironmentalLineContributor
{
    public function __construct(
        private readonly ContributionCalculator $calculator,
        private readonly PackagingDictionary $dictionary,
    ) {}

    /**
     * @param  array<string, mixed>  $header
     * @param  array<int, array<string, mixed>>  $items
     * @return array{items: list<array<string, mixed>>, notes: string|null, bookings: list<array<string, mixed>>}
     */
    public function linesFor(array $header, array $items): array
    {
        $none = ['items' => [], 'notes' => null, 'bookings' => []];
        $computed = $this->calculator->compute((string) $header['date'], (string) $header['currency'], (string) $header['contact_id'], $items);

        if ($computed === null) {
            return $none;
        }

        ['strategy' => $strategy, 'result' => $result] = $computed;
        $locale = $this->localeOf((string) $header['contact_id']);
        $contact = Contact::query()->find((string) $header['contact_id']);
        $lines = [];
        $bookings = [];
        $notices = [];

        foreach ($result->contributions as $contribution) {
            $bookings[] = $this->contributionBooking($contribution, $header, $result->displayMode, $contact, $strategy->country());
        }

        foreach ($result->chargedLines() as $contribution) {
            $lines[] = [
                'product_id' => null,
                'description' => $this->contributionDescription($contribution, $locale),
                'quantity' => '1',
                'unit_price' => $contribution->netAmount,
                'tax_rate' => $contribution->taxRate,
                'discount_percentage' => '0',
                'uom' => 'EA',
                'environmental_line' => $contribution->lineKey(),
            ];
        }

        foreach ($result->notices as $notice) {
            $notices[] = $this->dictionary->text($locale, 'PKG.NOTICE.'.$notice->code, $notice->params);
        }

        $deposits = $this->depositLines($header, $strategy->depositRegime()->sdiNature(), $locale);

        if ($deposits['items'] !== []) {
            array_push($lines, ...$deposits['items']);
            $bookings[] = ['kind' => 'deposit', 'ledger_ids' => $deposits['ledger_ids']];
            $notices[] = $this->dictionary->text($locale, 'PKG.NOTICE.'.$strategy->depositNoticeCode());
        }

        $notes = $notices === [] ? null : implode("\n", array_values(array_unique($notices)));

        if ($notes !== null) {
            $bookings[] = ['kind' => 'notice', 'text' => $notes];
        }

        return ['items' => $lines, 'notes' => $notes, 'bookings' => $bookings];
    }

    /**
     * @param  list<array<string, mixed>>  $bookings
     */
    public function book(string $invoiceId, array $bookings): void
    {
        $invoice = SalesInvoice::query()->find($invoiceId);

        if ($invoice === null) {
            return;
        }

        /** @var Collection<string, string> $itemIds */
        $itemIds = SalesInvoiceItem::query()->where('invoice_id', $invoiceId)->whereNotNull('environmental_line')->pluck('id', 'environmental_line');

        foreach ($bookings as $booking) {
            match ($booking['kind']) {
                'contribution' => EnvironmentalContributionEntry::create($this->entryAttributes($booking, $invoice, $itemIds->get((string) $booking['line_key']))),
                'deposit' => ReturnablePackagingLedgerEntry::query()->whereIn('id', (array) $booking['ledger_ids'])->update(['deposit_invoice_id' => $invoiceId]),
                'notice' => EnvironmentalDocumentNotice::create(['document_type' => 'invoice', 'document_id' => $invoiceId, 'notice_text' => (string) $booking['text']]),
                default => null,
            };
        }
    }

    /**
     * @param  array<string, mixed>  $header
     * @return array<string, mixed>
     */
    private function contributionBooking(ContributionLine $line, array $header, DisplayMode $display, ?Contact $contact, string $country): array
    {
        return [
            'kind' => 'contribution',
            'line_key' => $line->lineKey(),
            'date' => (string) $header['date'],
            'contact_id' => $contact?->id,
            'contact_country' => $contact?->country,
            'country_iso' => $country,
            'scheme' => $line->scheme->value,
            'tariff_code' => $line->tariffCode,
            'material' => $line->material,
            'weight_kg' => $line->weightKg,
            'units' => $line->units,
            'rate_per_kg' => $line->ratePerKg,
            'rate_per_unit' => $line->ratePerUnit,
            'gross_amount' => $line->grossAmount,
            'exempt_amount' => $line->exemptAmount,
            'net_amount' => $line->netAmount,
            'exempt_weight_kg' => $line->exemptWeightKg,
            'exemption_percentage' => $line->exemptionPercentage,
            'display_mode' => $display->value,
            'currency' => $line->currency,
            'tariff_id' => $line->tariffId,
            'conai_status' => $this->statusCode((string) $contact?->id),
        ];
    }

    /**
     * @param  array<string, mixed>  $booking
     * @return array<string, mixed>
     */
    private function entryAttributes(array $booking, SalesInvoice $invoice, ?string $itemId): array
    {
        return [
            'document_type' => 'invoice',
            'document_id' => (string) $invoice->id,
            'invoice_item_id' => $itemId,
            'document_date' => (string) $booking['date'],
            'contact_id' => $booking['contact_id'],
            'contact_country' => $booking['contact_country'] === null ? null : strtoupper(substr((string) $booking['contact_country'], 0, 2)),
            'country_iso' => $booking['country_iso'],
            'scheme' => $booking['scheme'],
            'tariff_code' => $booking['tariff_code'],
            'material' => $booking['material'],
            'weight_kg' => $booking['weight_kg'],
            'units' => $booking['units'],
            'rate_per_kg' => $booking['rate_per_kg'],
            'rate_per_unit' => $booking['rate_per_unit'],
            'gross_amount' => $booking['gross_amount'],
            'exempt_amount' => $booking['exempt_amount'],
            'net_amount' => $booking['net_amount'],
            'exempt_weight_kg' => $booking['exempt_weight_kg'],
            'exemption_percentage' => $booking['exemption_percentage'],
            'conai_status' => $booking['conai_status'],
            'display_mode' => $booking['display_mode'],
            'currency' => $booking['currency'],
            'tariff_id' => $booking['tariff_id'],
        ];
    }

    /**
     * The deposit lines of the returnable containers delivered with the delivery note being billed (movements not yet invoiced).
     *
     * @param  array<string, mixed>  $header
     * @return array{items: list<array<string, mixed>>, ledger_ids: list<string>}
     */
    private function depositLines(array $header, ?string $nature, string $locale): array
    {
        $deliveryNoteId = $header['delivery_note_id'] ?? null;

        if (! is_string($deliveryNoteId) || $deliveryNoteId === '') {
            return ['items' => [], 'ledger_ids' => []];
        }

        $rows = ReturnablePackagingLedgerEntry::query()
            ->where('document_type', 'delivery_note')
            ->where('document_id', $deliveryNoteId)
            ->where('movement_type', MovementType::DeliveryOut->value)
            ->whereNull('deposit_invoice_id')
            ->get();

        $types = ReturnableContainerType::query()->whereIn('id', $rows->pluck('container_type_id')->unique()->all())->get()->keyBy('id');
        $items = [];

        foreach ($rows->groupBy('container_type_id') as $typeId => $group) {
            $type = $types->get($typeId);
            $quantity = $group->reduce(static fn (string $sum, ReturnablePackagingLedgerEntry $row): string => Dec::add($sum, (string) $row->delivered_qty), '0');

            if ($type === null || ! Dec::isPositive($quantity)) {
                continue;
            }

            $items[] = [
                'product_id' => null,
                'description' => $this->dictionary->text($locale, 'PKG.PRINT.DEPOSIT_LINE', ['container' => $type->name]),
                'quantity' => $quantity,
                'unit_price' => (string) $type->deposit_unit_value,
                'tax_rate' => '0',
                'discount_percentage' => '0',
                'uom' => 'EA',
                'natura' => $nature,
                'environmental_line' => 'DEPOSIT:'.$type->id,
            ];
        }

        return ['items' => $items, 'ledger_ids' => $rows->pluck('id')->map(static fn ($id): string => (string) $id)->all()];
    }

    private function contributionDescription(ContributionLine $line, string $locale): string
    {
        $label = $line->material !== null
            ? $this->dictionary->label($locale, 'MATERIAL', $line->material)
            : $this->dictionary->text($locale, 'PKG.TARIFF.'.$line->tariffCode);

        return $this->dictionary->text($locale, 'PKG.PRINT.CONTRIBUTION_LINE', [
            'scheme' => $this->dictionary->label($locale, 'SCHEME', $line->scheme->value),
            'label' => $label,
        ]);
    }

    private function statusCode(string $contactId): ?string
    {
        return $contactId === '' ? null : app(PartnerProfileService::class)->statusOf($contactId)->status->value;
    }

    private function localeOf(string $contactId): string
    {
        $language = Contact::query()->whereKey($contactId)->value('document_language');

        return $this->dictionary->language(is_string($language) && $language !== '' ? $language : $this->dictionary->requestLocale());
    }
}
