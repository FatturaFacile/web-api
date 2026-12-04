<?php

declare(strict_types=1);

namespace Modules\SupplierCatalog\Application\Services;

use App\Models\Tenant;
use Illuminate\Support\Collection;
use Modules\SupplierCatalog\Contracts\PreferentialOriginPolicy;
use Modules\SupplierCatalog\Domain\Enums\OriginDocumentType;
use Modules\SupplierCatalog\Domain\Enums\PreferentialStatus;
use Modules\SupplierCatalog\Models\SupplierOriginDocument;
use Modules\SupplierCatalog\Models\SupplierOriginDocumentItem;
use Modules\SupplierCatalog\Models\SupplierOriginStatus;

/**
 * Adds the customs duty to the offers of the price comparison. The standard duty of the article applies, unless the status is
 * certified, a free trade agreement covers the origin country and the country of the company, and a proof of origin valid today
 * (EUR.1, REX declaration or approved exporter authorisation, as the agreement allows) covers the article: then the preferential
 * duty rate applies, zero for most agreements. A claimed or certified status without a valid proof keeps the standard duty and
 * the offer says why.
 */
final class OriginDutyResolver
{
    public function __construct(private readonly PreferentialOriginPolicy $policy) {}

    /**
     * @param  list<array<string, mixed>>  $offers
     * @return list<array<string, mixed>>
     */
    public function enrich(string $tenantId, array $offers): array
    {
        if ($offers === []) {
            return $offers;
        }

        $today = now()->startOfDay();
        $supplierIds = array_values(array_unique(array_map(static fn (array $offer): string => (string) $offer['supplier_id'], $offers)));
        $itemIds = array_values(array_unique(array_map(static fn (array $offer): string => (string) $offer['item_id'], $offers)));
        $country = strtoupper((string) Tenant::query()->whereKey($tenantId)->value('country'));

        /** @var Collection<int, SupplierOriginStatus> $statuses */
        $statuses = SupplierOriginStatus::query()
            ->whereIn('supplier_id', $supplierIds)
            ->where(static fn ($query) => $query->whereNull('item_id')->orWhereIn('item_id', $itemIds))
            ->where(static fn ($query) => $query->whereNull('valid_from')->orWhere('valid_from', '<=', $today->toDateString()))
            ->where(static fn ($query) => $query->whereNull('valid_until')->orWhere('valid_until', '>=', $today->toDateString()))
            ->get();

        /** @var Collection<int, SupplierOriginDocument> $documents */
        $documents = SupplierOriginDocument::query()
            ->whereIn('supplier_id', $supplierIds)
            ->where('status', SupplierOriginDocument::Active)
            ->whereDate('issue_date', '<=', $today->toDateString())
            ->where(static fn ($query) => $query->whereNull('valid_until')->orWhereDate('valid_until', '>=', $today->toDateString()))
            ->get();

        $links = SupplierOriginDocumentItem::query()->whereIn('document_id', $documents->pluck('id'))->get()->toBase()->groupBy('document_id');

        foreach ($offers as $index => $offer) {
            $supplierId = (string) $offer['supplier_id'];
            $itemId = (string) $offer['item_id'];
            $status = $statuses->first(static fn (SupplierOriginStatus $row): bool => $row->supplier_id === $supplierId && $row->item_id === $itemId)
                ?? $statuses->first(static fn (SupplierOriginStatus $row): bool => $row->supplier_id === $supplierId && $row->item_id === null);

            if ($status === null) {
                continue;
            }

            $offers[$index] = array_merge($offer, $this->evaluate($status, $supplierId, $itemId, $country, $documents, $links));
        }

        return $offers;
    }

    /**
     * @param  Collection<int, SupplierOriginDocument>  $documents
     * @param  Collection<array-key, Collection<int, SupplierOriginDocumentItem>>  $links
     * @return array<string, mixed>
     */
    private function evaluate(SupplierOriginStatus $status, string $supplierId, string $itemId, string $country, Collection $documents, Collection $links): array
    {
        $result = [
            'origin_country' => $status->origin_country,
            'hs_code' => $status->hs_code,
            'duty_rate_percent' => $status->duty_rate_percent,
            'preferential_applied' => false,
            'origin_agreement' => null,
            'origin_warning' => null,
        ];

        if ($status->preferential_status === PreferentialStatus::NONE || $status->preferential_duty_rate_percent === null) {
            return $result;
        }

        $agreement = $this->policy->agreementBetween($status->origin_country, $country, $status->agreement_code);

        if ($agreement === null) {
            return ['origin_warning' => 'no_agreement'] + $result;
        }

        $result['origin_agreement'] = $agreement['code'];
        $proof = $documents->first(fn (SupplierOriginDocument $document): bool => $this->proves($document, $agreement, $supplierId, $itemId, $links));

        if ($status->preferential_status === PreferentialStatus::CLAIMED) {
            return ['origin_warning' => 'certificate_missing'] + $result;
        }

        if ($proof === null) {
            return ['origin_warning' => 'certificate_missing_or_expired'] + $result;
        }

        return ['duty_rate_percent' => $status->preferential_duty_rate_percent, 'preferential_applied' => true, 'origin_document_id' => (string) $proof->id] + $result;
    }

    /**
     * @param  array{code: string, supports_rex: bool, supports_approved_exporter: bool}  $agreement
     * @param  Collection<array-key, Collection<int, SupplierOriginDocumentItem>>  $links
     */
    private function proves(SupplierOriginDocument $document, array $agreement, string $supplierId, string $itemId, Collection $links): bool
    {
        if ($document->supplier_id !== $supplierId) {
            return false;
        }

        if ($document->agreement_code !== null && $document->agreement_code !== $agreement['code']) {
            return false;
        }

        $allowed = match ($document->document_type) {
            OriginDocumentType::EUR1 => true,
            OriginDocumentType::REX_DECLARATION => $agreement['supports_rex'],
            OriginDocumentType::APPROVED_EXPORTER => $agreement['supports_approved_exporter'],
        };

        if (! $allowed) {
            return false;
        }

        $covered = $links->get($document->id);

        return $covered === null || $covered->isEmpty() || $covered->contains(static fn (SupplierOriginDocumentItem $link): bool => $link->item_id === $itemId);
    }
}
