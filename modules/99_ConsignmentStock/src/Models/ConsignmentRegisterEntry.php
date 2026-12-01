<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use LogicException;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\IntrastatSection;
use Modules\ConsignmentStock\Domain\Enums\RegisterMovementType;

/**
 * Row of the chronological register of Art. 50 co. 5-bis DL 331/1993. The register is audit grade: a row is written once and is never changed or deleted.
 *
 * @property int $entry_number
 * @property string $agreement_id
 * @property string|null $lot_position_id
 * @property CarbonInterface $entry_date
 * @property RegisterMovementType $movement_type
 * @property Direction $direction
 * @property string $partner_id
 * @property string|null $partner_vat_number
 * @property string|null $partner_country
 * @property string|null $ddt_number
 * @property CarbonInterface|null $ddt_date
 * @property string $product_id
 * @property string|null $batch_or_serial_number
 * @property float $quantity_loaded
 * @property float $quantity_unloaded
 * @property float $quantity_returned
 * @property string|null $invoice_reference
 * @property string|null $invoice_id
 * @property IntrastatSection|null $intrastat_section
 * @property string|null $fiscal_note
 */
final class ConsignmentRegisterEntry extends BaseEnterpriseModel
{
    protected $table = 'consignment_stock_register_entries';

    protected static function booted(): void
    {
        self::updating(static function (): void {
            throw new LogicException('A row of the consignment register is immutable.');
        });

        self::deleting(static function (): void {
            throw new LogicException('A row of the consignment register is never deleted.');
        });
    }

    protected function casts(): array
    {
        return [
            'entry_number' => 'integer',
            'entry_date' => 'date',
            'ddt_date' => 'date',
            'movement_type' => RegisterMovementType::class,
            'direction' => Direction::class,
            'intrastat_section' => IntrastatSection::class,
            'quantity_loaded' => 'float',
            'quantity_unloaded' => 'float',
            'quantity_returned' => 'float',
        ];
    }

    /**
     * @return BelongsTo<ConsignmentAndApprovalStockAgreement, $this>
     */
    public function agreement(): BelongsTo
    {
        return $this->belongsTo(ConsignmentAndApprovalStockAgreement::class, 'agreement_id');
    }
}
