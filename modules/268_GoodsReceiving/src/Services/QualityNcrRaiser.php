<?php

declare(strict_types=1);

namespace Modules\GoodsReceiving\Services;

use App\Models\Tenant;
use App\Services\Tenancy\TenantContext;
use Illuminate\Support\Facades\DB;
use Modules\GoodsReceiving\Contracts\NonConformanceRaiserInterface;
use Modules\QualityInspection\Application\Commands\OpenNonConformanceReportCommand;
use Modules\QualityInspection\Domain\Enums\NcrSeverity;
use Modules\QualityInspection\Domain\Enums\NcrSource;
use Modules\QualityInspection\Services\NcrService;

/**
 * Adapter on the quality module (Mod 066): opens the NCR through its own service, so numbering, audit and quarantine
 * rules stay in one place.
 */
final readonly class QualityNcrRaiser implements NonConformanceRaiserInterface
{
    public function __construct(private NcrService $ncrs, private TenantContext $tenants) {}

    public function raiseSupplierDefect(string $title, string $severity, ?string $description, string $supplierId, ?string $stockItemId, string $quantity, ?string $unit, ?string $originLocationId, ?string $actorId): array
    {
        $productId = $stockItemId !== null ? DB::table('stock_items')->where('id', $stockItemId)->value('product_id') : null;
        $tenantId = $this->tenants->getTenant()?->id;
        $currency = $tenantId !== null ? Tenant::query()->whereKey($tenantId)->value('default_currency') : null;

        $ncr = $this->ncrs->open(new OpenNonConformanceReportCommand(
            title: $title,
            source: NcrSource::SUPPLIER_DEFECT,
            severity: NcrSeverity::from($severity),
            description: $description,
            productId: $productId !== null ? (string) $productId : null,
            supplierId: $supplierId,
            quantity: (float) $quantity,
            unit: $unit,
            originLocationId: $originLocationId,
            currency: (string) ($currency ?? 'EUR'),
            actorId: $actorId,
        ));

        return ['id' => (string) $ncr->id, 'number' => (string) $ncr->number, 'severity' => (string) $ncr->severity];
    }
}
