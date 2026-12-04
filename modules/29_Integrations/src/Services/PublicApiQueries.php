<?php

declare(strict_types=1);

namespace Modules\Integrations\Services;

use App\Models\Contact;
use Illuminate\Contracts\Pagination\LengthAwarePaginator;
use Illuminate\Database\Eloquent\Collection;
use Modules\Communication\Models\CommunicationTemplate;
use Modules\Invoicing\Contracts\InvoicingServiceInterface;
use Modules\Invoicing\Models\SalesInvoice;
use Modules\SDI\Models\FpaDocument;
use Modules\Treasury\Models\F24Delegation;

/**
 * Reads and writes behind the public API. Every query goes through the tenant-scoped models, so an API key only ever
 * sees the data of its own tenant.
 */
final class PublicApiQueries
{
    public function __construct(private readonly InvoicingServiceInterface $invoicing) {}

    /**
     * @param  array<string, mixed>  $filters
     * @return LengthAwarePaginator<int, SalesInvoice>
     */
    public function invoices(array $filters, int $perPage): LengthAwarePaginator
    {
        $query = SalesInvoice::query()->orderByDesc('date')->orderByDesc('created_at');

        foreach (['status' => 'status', 'invoice_type' => 'invoice_type', 'payment_status' => 'payment_status', 'client_id' => 'contact_id'] as $filter => $column) {
            if (isset($filters[$filter])) {
                $query->where($column, $filters[$filter]);
            }
        }

        if (isset($filters['number'])) {
            $query->whereRaw('LOWER(invoice_number) LIKE ?', [$this->like((string) $filters['number'])]);
        }
        if (isset($filters['date_from'])) {
            $query->whereDate('date', '>=', $filters['date_from']);
        }
        if (isset($filters['date_to'])) {
            $query->whereDate('date', '<=', $filters['date_to']);
        }

        return $query->paginate($perPage);
    }

    /**
     * The invoice with its lines and instalments; its latest SDI transmission is set as the "sdi" relation.
     */
    public function invoice(string $id): SalesInvoice
    {
        $invoice = SalesInvoice::query()->with(['items', 'installments'])->findOrFail($id);
        $invoice->setRelation('sdi', FpaDocument::query()->where('invoice_id', $invoice->id)->latest('created_at')->first());

        return $invoice;
    }

    /**
     * Creates the document as a draft (or proforma), never issued and never sent to SDI.
     *
     * @param  array<string, mixed>  $data
     */
    public function createInvoice(string $tenantId, array $data): SalesInvoice
    {
        $items = array_map(static fn (array $line): array => [
            'description' => $line['description'],
            'quantity' => $line['quantity'],
            'unit_price' => $line['unit_price'],
            'tax_rate' => $line['tax_rate'],
            'discount_percentage' => $line['discount_percentage'] ?? 0,
        ], $data['lines']);

        return $this->invoicing->createInvoice(array_filter([
            'tenant_id' => $tenantId,
            'contact_id' => $data['client_id'],
            'invoice_type' => $data['invoice_type'] ?? 'standard',
            'date' => $data['date'] ?? null,
            'due_date' => $data['due_date'] ?? null,
            'currency' => $data['currency'] ?? null,
            'notes' => $data['notes'] ?? null,
        ], static fn (mixed $value): bool => $value !== null), $items);
    }

    /**
     * @return LengthAwarePaginator<int, Contact>
     */
    public function clients(?string $search, int $perPage): LengthAwarePaginator
    {
        $query = Contact::query()->orderBy('company_name')->orderBy('last_name');

        if ($search !== null && $search !== '') {
            $term = $this->like($search);
            $query->where(function ($q) use ($term): void {
                foreach (['company_name', 'first_name', 'last_name', 'email', 'vat_number', 'fiscal_code'] as $column) {
                    $q->orWhereRaw("LOWER({$column}) LIKE ?", [$term]);
                }
            });
        }

        return $query->paginate($perPage);
    }

    /**
     * Unpaid F24 forms due within the window (overdue ones included unless asked otherwise).
     *
     * @return Collection<int, F24Delegation>
     */
    public function f24Deadlines(int $daysAhead, bool $includeOverdue): Collection
    {
        $today = now()->startOfDay();
        $query = F24Delegation::query()
            ->whereNotIn('status', [F24Delegation::PAID, F24Delegation::SETTLED])
            ->whereDate('payment_date', '<=', $today->copy()->addDays($daysAhead))
            ->orderBy('payment_date');

        if (! $includeOverdue) {
            $query->whereDate('payment_date', '>=', $today);
        }

        return $query->limit(200)->get();
    }

    /**
     * @param  array<string, mixed>  $filters
     * @return Collection<int, CommunicationTemplate>
     */
    public function templates(array $filters): Collection
    {
        $query = CommunicationTemplate::query()->where('is_active', true)->orderBy('code')->orderBy('locale');

        foreach (['channel', 'locale', 'code'] as $filter) {
            if (isset($filters[$filter])) {
                $query->where($filter, $filters[$filter]);
            }
        }

        return $query->limit(500)->get();
    }

    private function like(string $term): string
    {
        return '%'.str_replace(['\\', '%', '_'], ['\\\\', '\\%', '\\_'], mb_strtolower(trim($term))).'%';
    }
}
