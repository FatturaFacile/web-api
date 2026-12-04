<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Application\Services;

use App\Models\Contact;
use App\Services\Tenancy\TenantContext;
use DateTimeInterface;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;
use Modules\ConsignmentStock\Domain\Fiscal\FiscalStrategyResolver;
use Modules\ConsignmentStock\Domain\Services\EuMembership;
use Modules\ConsignmentStock\Models\ConsignmentAndApprovalStockAgreement;
use Modules\ConsignmentStock\Models\ConsignmentRegisterEntry;

/**
 * Writes the chronological register of Art. 50 co. 5-bis DL 331/1993 (audit grade, append only). Every movement of a consignment agreement is recorded once with
 * the partner, the delivery note, the product and lot, the quantities and the INTRASTAT section that the fiscal strategy assigns.
 */
final class ConsignmentRegisterWriter
{
    public function __construct(
        private readonly FiscalStrategyResolver $strategies,
        private readonly EuMembership $eu,
        private readonly TenantContext $tenantContext,
    ) {}

    /**
     * @param  array{lot_position_id?: ?string, product_id: string, batch_or_serial_number?: ?string, loaded?: float, unloaded?: float, returned?: float, ddt_number?: ?string, ddt_date?: DateTimeInterface|string|null, invoice_id?: ?string, invoice_reference?: ?string, date?: DateTimeInterface|string|null}  $movement
     */
    public function record(ConsignmentAndApprovalStockAgreement $agreement, RegisterMovementType $type, array $movement): ConsignmentRegisterEntry
    {
        $partner = Contact::query()->find($agreement->partner_id);
        $strategy = $this->strategies->for($agreement->fiscal_jurisdiction);
        $companyCountry = $this->tenantContext->getTenant()?->country;
        $crossBorder = $this->eu->isCrossBorder($companyCountry, $partner?->country);

        return ConsignmentRegisterEntry::create([
            'tenant_id' => $this->tenantContext->getTenantId(),
            'entry_number' => $this->nextNumber(),
            'agreement_id' => $agreement->id,
            'lot_position_id' => $movement['lot_position_id'] ?? null,
            'entry_date' => $movement['date'] ?? now()->toDateString(),
            'movement_type' => $type->value,
            'direction' => $agreement->direction->value,
            'partner_id' => $agreement->partner_id,
            'partner_vat_number' => $partner?->vat_number,
            'partner_country' => $partner?->country,
            'ddt_number' => $movement['ddt_number'] ?? null,
            'ddt_date' => $movement['ddt_date'] ?? null,
            'product_id' => $movement['product_id'],
            'batch_or_serial_number' => $movement['batch_or_serial_number'] ?? null,
            'quantity_loaded' => $movement['loaded'] ?? 0,
            'quantity_unloaded' => $movement['unloaded'] ?? 0,
            'quantity_returned' => $movement['returned'] ?? 0,
            'invoice_id' => $movement['invoice_id'] ?? null,
            'invoice_reference' => $movement['invoice_reference'] ?? null,
            'intrastat_section' => $strategy->intrastatSection($agreement->direction, $type, $crossBorder)?->value,
            'fiscal_note' => $strategy->registerNoteKey($agreement->direction, $type),
        ]);
    }

    private function nextNumber(): int
    {
        return (int) ConsignmentRegisterEntry::query()->withTrashed()->max('entry_number') + 1;
    }
}
