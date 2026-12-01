<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Contracts\PdfGenerator;
use App\Models\Contact;
use App\Models\Product;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Builder;
use Illuminate\Support\Facades\Auth;
use Modules\DangerousGoods\Models\CustomerSdsDelivery;

/**
 * Read side of the evidentiary ledger of the safety data sheets: the filtered list and the export for REACH, OPChim and SUVA inspections (CSV and PDF).
 */
final class SdsLedgerService
{
    private const array COLUMNS = ['sent_at', 'customer', 'product', 'revision', 'language', 'trigger', 'channel', 'recipient', 'sha256', 'status', 'message_id', 'error'];

    public function __construct(private readonly PdfGenerator $pdf, private readonly AdrDictionary $dictionary) {}

    /**
     * @param  array<string, mixed>  $filters  customer_id, product_id, status, trigger, from, to
     */
    public function paginate(array $filters, int $perPage = 25): LengthAwarePaginator
    {
        return $this->query($filters)->with(['revision'])->paginate($perPage);
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return array{content: string, filename: string, mime: string}
     */
    public function export(array $filters, string $format): array
    {
        $rows = $this->rows($filters);
        $stamp = now()->format('Ymd-His');

        if ($format === 'pdf') {
            $language = $this->dictionary->language(Auth::user()?->locale ?? app()->getLocale());

            return [
                'content' => $this->pdf->render('dangerous-goods::ledger', [
                    'text' => $this->dictionary->phrases($language, 'ADR.LEDGER.'),
                    'columns' => self::COLUMNS,
                    'rows' => $rows,
                    'generatedAt' => now()->format('Y-m-d H:i'),
                ]),
                'filename' => 'sds-ledger-'.$stamp.'.pdf',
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

        return ['content' => $csv, 'filename' => 'sds-ledger-'.$stamp.'.csv', 'mime' => 'text/csv'];
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return list<array<string, string|null>>
     */
    private function rows(array $filters): array
    {
        $rows = [];

        foreach ($this->query($filters)->with(['revision'])->limit(5000)->get() as $delivery) {
            $customer = Contact::query()->find($delivery->customer_id);
            $product = Product::query()->find($delivery->product_id);

            $rows[] = [
                'sent_at' => $delivery->sent_at?->toDateTimeString() ?? $delivery->created_at?->toDateTimeString(),
                'customer' => $customer?->company_name ?: trim((string) $customer?->first_name.' '.(string) $customer?->last_name),
                'product' => $product?->name,
                'revision' => $delivery->revision?->version_number,
                'language' => $delivery->language_sent,
                'trigger' => $delivery->trigger_type->value,
                'channel' => $delivery->dispatch_channel->value,
                'recipient' => $delivery->recipient_pec ?? $delivery->recipient_email,
                'sha256' => $delivery->sds_sha256_snapshot,
                'status' => $delivery->delivery_status->value,
                'message_id' => $delivery->provider_message_id,
                'error' => $delivery->error_message,
            ];
        }

        return $rows;
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Builder<CustomerSdsDelivery>
     */
    private function query(array $filters): Builder
    {
        return CustomerSdsDelivery::query()
            ->when(! empty($filters['customer_id']), static fn (Builder $query) => $query->where('customer_id', $filters['customer_id']))
            ->when(! empty($filters['product_id']), static fn (Builder $query) => $query->where('product_id', $filters['product_id']))
            ->when(! empty($filters['status']), static fn (Builder $query) => $query->where('delivery_status', $filters['status']))
            ->when(! empty($filters['trigger']), static fn (Builder $query) => $query->where('trigger_type', $filters['trigger']))
            ->when(! empty($filters['from']), static fn (Builder $query) => $query->whereDate('created_at', '>=', $filters['from']))
            ->when(! empty($filters['to']), static fn (Builder $query) => $query->whereDate('created_at', '<=', $filters['to']))
            ->orderByDesc('created_at');
    }
}
