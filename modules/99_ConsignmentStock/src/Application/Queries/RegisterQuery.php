<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Queries;

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Models\Product;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Modules\ConsignmentStock\Application\Services\ConsignmentDictionary;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;

/** The official register of Art. 50 co. 5-bis DL 331/1993: the filtered chronological list and its CSV / PDF export. */
final class RegisterQuery
{
    private const array COLUMNS = [
        'entry_number', 'entry_date', 'movement_type', 'partner', 'partner_vat_number', 'partner_country', 'ddt_number', 'ddt_date', 'product', 'batch_or_serial_number',
        'quantity_loaded', 'quantity_unloaded', 'quantity_returned', 'invoice_reference', 'intrastat_section',
    ];

    public function __construct(private readonly PdfGenerator $pdf, private readonly ConsignmentDictionary $dictionary) {}

    /**
     * @param  array<string, mixed>  $filters  from, to, agreement_id, partner_id, movement_type, intrastat_section
     */
    public function paginate(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        return $this->builder($filters)->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return array{content: string, filename: string, mime: string}
     */
    public function export(array $filters, string $format, ?string $locale): array
    {
        $rows = $this->rows($filters);
        $stamp = now()->format('Ymd-His');

        if ($format === 'pdf') {
            $language = $this->dictionary->language($locale);

            return [
                'content' => $this->pdf->render('consignment-stock::register', [
                    'text' => $this->dictionary->phrases($language, 'CONSIGNMENT.REGISTER.'),
                    'columns' => self::COLUMNS,
                    'rows' => $rows,
                    'generatedAt' => now()->format('Y-m-d H:i'),
                ]),
                'filename' => 'consignment-register-'.$stamp.'.pdf',
                'mime' => 'application/pdf',
            ];
        }

        $handle = fopen('php://temp', 'r+');
        fputcsv($handle, self::COLUMNS, ';');

        foreach ($rows as $row) {
            fputcsv($handle, array_map(static fn (mixed $value): string => (string) $value, array_values($row)), ';');
        }

        rewind($handle);
        $csv = (string) stream_get_contents($handle);
        fclose($handle);

        return ['content' => $csv, 'filename' => 'consignment-register-'.$stamp.'.csv', 'mime' => 'text/csv'];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<ConsignmentRegisterEntry>
     */
    public function builder(array $filters): Builder
    {
        return ConsignmentRegisterEntry::query()
            ->when(! empty($filters['from']), static fn (Builder $query) => $query->whereDate('entry_date', '>=', $filters['from']))
            ->when(! empty($filters['to']), static fn (Builder $query) => $query->whereDate('entry_date', '<=', $filters['to']))
            ->when(! empty($filters['agreement_id']), static fn (Builder $query) => $query->where('agreement_id', $filters['agreement_id']))
            ->when(! empty($filters['partner_id']), static fn (Builder $query) => $query->where('partner_id', $filters['partner_id']))
            ->when(! empty($filters['movement_type']), static fn (Builder $query) => $query->where('movement_type', $filters['movement_type']))
            ->when(! empty($filters['intrastat_section']), static fn (Builder $query) => $query->where('intrastat_section', $filters['intrastat_section']))
            ->orderBy('entry_number');
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return list<array<string, scalar|null>>
     */
    private function rows(array $filters): array
    {
        $entries = $this->builder($filters)->limit(10000)->get();
        $partners = Contact::query()->whereIn('id', $entries->pluck('partner_id')->unique()->all())->get()->keyBy('id');
        $products = Product::query()->whereIn('id', $entries->pluck('product_id')->unique()->all())->get()->keyBy('id');

        return $entries->map(static function (ConsignmentRegisterEntry $entry) use ($partners, $products): array {
            $partner = $partners[$entry->partner_id] ?? null;

            return [
                'entry_number' => $entry->entry_number,
                'entry_date' => $entry->entry_date->toDateString(),
                'movement_type' => $entry->movement_type->value,
                'partner' => $partner?->company_name ?: trim((string) $partner?->first_name.' '.(string) $partner?->last_name),
                'partner_vat_number' => $entry->partner_vat_number,
                'partner_country' => $entry->partner_country,
                'ddt_number' => $entry->ddt_number,
                'ddt_date' => $entry->ddt_date?->toDateString(),
                'product' => $products[$entry->product_id]->name ?? null,
                'batch_or_serial_number' => $entry->batch_or_serial_number,
                'quantity_loaded' => $entry->quantity_loaded,
                'quantity_unloaded' => $entry->quantity_unloaded,
                'quantity_returned' => $entry->quantity_returned,
                'invoice_reference' => $entry->invoice_reference,
                'intrastat_section' => $entry->intrastat_section?->value,
            ];
        })->all();
    }
}
