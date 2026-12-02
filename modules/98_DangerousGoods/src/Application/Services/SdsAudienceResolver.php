<?php

declare(strict_types=1);

namespace Modules\DangerousGoods\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use Carbon\CarbonImmutable;
use Illuminate\Support\Facades\DB;
use Modules\DangerousGoods\Models\ProductDangerousProfile;

/**
 * Who receives the safety data sheet of a product: the B2B customers that bought it on a delivery note or an invoice within the last twelve months.
 * A B2B customer has a VAT number or a company name; erased (anonymised) and processing-restricted contacts are left out.
 */
final class SdsAudienceResolver
{
    private const array INACTIVE_DELIVERY_NOTES = ['draft', 'cancelled'];

    private const array INACTIVE_INVOICES = ['draft', 'cancelled', 'void', 'voided', 'rejected'];

    public function __construct(private readonly TenantContext $tenantContext) {}

    /**
     * @return list<string> customer (contact) ids
     */
    public function customersWhoBought(string $productId, ?CarbonImmutable $now = null): array
    {
        $cutoff = ($now ?? CarbonImmutable::now())->subMonths((int) config('dangerous_goods.sds.redispatch_months', 12))->startOfDay()->toDateString();
        $tenantId = $this->tenantContext->getTenantId();

        $fromNotes = DB::table('delivery_note_items as i')
            ->join('delivery_notes as d', 'd.id', '=', 'i.delivery_note_id')
            ->where('i.product_id', $productId)
            ->when($tenantId !== null, static fn ($query) => $query->where('d.tenant_id', $tenantId))
            ->whereNull('d.deleted_at')->whereNull('i.deleted_at')
            ->whereNotIn('d.status', self::INACTIVE_DELIVERY_NOTES)
            ->where('d.date', '>=', $cutoff)
            ->whereNotNull('d.contact_id')
            ->pluck('d.contact_id');

        $fromInvoices = DB::table('invoice_items as i')
            ->join('invoices as v', 'v.id', '=', 'i.invoice_id')
            ->where('i.product_id', $productId)
            ->when($tenantId !== null, static fn ($query) => $query->where('v.tenant_id', $tenantId))
            ->whereNull('v.deleted_at')->whereNull('i.deleted_at')
            ->whereNotIn('v.status', self::INACTIVE_INVOICES)
            ->where('v.date', '>=', $cutoff)
            ->whereNotNull('v.contact_id')
            ->pluck('v.contact_id');

        $ids = $fromNotes->merge($fromInvoices)->map(static fn (mixed $id): string => (string) $id)->unique()->values()->all();

        if ($ids === []) {
            return [];
        }

        return Contact::query()->whereIn('id', $ids)
            ->whereNull('anonymized_at')->whereNull('processing_restricted_at')
            ->where(static fn ($query) => $query->whereNotNull('vat_number')->orWhereNotNull('company_name'))
            ->pluck('id')->map(static fn (mixed $id): string => (string) $id)->values()->all();
    }

    /** Products of the profile table that have dangerous goods data and an active sheet: used by the document triggers. */
    public function dangerousProductIds(array $productIds): array
    {
        if ($productIds === []) {
            return [];
        }

        return ProductDangerousProfile::query()->whereIn('product_id', $productIds)->where('is_dangerous_good', true)->pluck('product_id')
            ->map(static fn (mixed $id): string => (string) $id)->values()->all();
    }
}
