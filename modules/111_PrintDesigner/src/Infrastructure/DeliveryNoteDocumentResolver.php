<?php

declare(strict_types=1);

namespace Modules\PrintDesigner\Infrastructure;

use App\Models\DeliveryNote;
use App\Models\Tenant;
use Illuminate\Support\Carbon;
use Modules\PrintDesigner\Application\Contracts\DocumentDataResolver;
use Modules\PrintDesigner\Application\Services\RecipientLocale;
use Modules\PrintDesigner\Application\Support\RenderDocument;
use Modules\PrintDesigner\Domain\Enums\DocumentType;
use Modules\PrintDesigner\Domain\Exceptions\PrintDesignerException;
use Modules\PrintDesigner\Models\TenantLetterheadProfile;

/**
 * A stored delivery note (DDT) as render data: recipient, goods lines and the mandatory transport fields of DPR 472/1996.
 */
final class DeliveryNoteDocumentResolver implements DocumentDataResolver
{
    public function __construct(private readonly DocumentDataBuilder $builder, private readonly BrandAssets $brands) {}

    public function supports(DocumentType $type): bool
    {
        return $type === DocumentType::DELIVERY_NOTE_DDT;
    }

    public function resolve(string $documentId, ?TenantLetterheadProfile $brand = null, bool $withXml = false): RenderDocument
    {
        $note = DeliveryNote::query()->with(['contact.addresses', 'items'])->find($documentId);

        if ($note === null) {
            throw PrintDesignerException::because('document_not_found', ['id' => $documentId], 404);
        }

        $tenant = Tenant::query()->find($note->tenant_id) ?? throw PrintDesignerException::because('document_not_found', ['id' => $documentId], 404);
        $customer = $this->builder->customer($note->contact);
        $country = $customer['Country'] ?: null;
        $language = RecipientLocale::resolve($note->contact?->document_language, null, $country, 'it');
        $currency = strtoupper((string) ($note->currency ?: $tenant->default_currency));
        $lines = [];

        foreach ($note->items as $index => $item) {
            $lines[] = ['Line' => [
                'Position' => $index + 1,
                'Description' => (string) $item->description,
                'Quantity' => (float) $item->quantity,
                'Unit' => (string) $item->uom,
                'Batch' => $item->batch_number,
            ]];
        }

        return new RenderDocument(
            DocumentType::DELIVERY_NOTE_DDT,
            $language,
            $country,
            $currency,
            [
                'Document' => [
                    'Number' => (string) $note->ddt_number,
                    'Date' => $note->date->toDateString(),
                    'Type' => 'ddt',
                    'Currency' => $currency,
                    'Language' => $language,
                    'Notes' => $note->notes,
                    'Customer' => $customer,
                ],
                'Company' => $this->builder->company($tenant),
                'Brand' => $this->brands->data($brand, (string) ($tenant->legal_name ?: $tenant->name)),
                'Legal' => $this->builder->legal($language),
                'Transport' => [
                    'Reason' => (string) $note->transport_reason,
                    'GoodsAppearance' => (string) $note->goods_appearance,
                    'PackagesCount' => (int) $note->packages_count,
                    'GrossWeight' => $note->gross_weight_kg === null ? null : (float) $note->gross_weight_kg,
                    'NetWeight' => $note->net_weight_kg === null ? null : (float) $note->net_weight_kg,
                    'StartDateTime' => $note->departure_time === null ? $note->date->toDateString() : Carbon::parse($note->departure_time)->toDateTimeString(),
                    'Port' => (string) ($note->carriage_terms ?: $note->shipping_terms),
                    'Carrier' => (string) ($note->carrier_name ?: $note->courier),
                    'LicensePlate' => $note->carrier_license_plate,
                    'DestinationAddress' => is_string($note->shipping_address) ? $note->shipping_address : null,
                ],
            ],
            $lines,
            [],
            null,
            'ddt-'.preg_replace('/[^A-Za-z0-9_-]+/', '-', (string) $note->ddt_number),
        );
    }

    public function lookup(?string $search, int $limit = 20): array
    {
        $query = DeliveryNote::query()->with('contact:id,company_name,first_name,last_name,document_language,country')->latest('date');

        if ($search !== null && trim($search) !== '') {
            $query->where('ddt_number', 'like', '%'.str_replace(['%', '_'], ['\\%', '\\_'], trim($search)).'%');
        }

        return $query->limit($limit)->get()->map(static fn (DeliveryNote $note): array => [
            'id' => (string) $note->getKey(),
            'number' => (string) $note->ddt_number,
            'label' => trim($note->ddt_number.' · '.($note->contact?->company_name ?: trim($note->contact?->first_name.' '.$note->contact?->last_name))),
            'language' => RecipientLocale::resolve($note->contact?->document_language, null, $note->contact?->country),
        ])->all();
    }
}
