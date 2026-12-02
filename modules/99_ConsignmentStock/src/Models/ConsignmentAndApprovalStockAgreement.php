<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Models;

use App\Models\Contact;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Modules\ConsignmentStock\Domain\Enums\AgreementStatus;
use Modules\ConsignmentStock\Domain\Enums\AgreementType;
use Modules\ConsignmentStock\Domain\Enums\Direction;
use Modules\ConsignmentStock\Domain\Enums\FiscalJurisdiction;
use Modules\Inventory\Models\Warehouse;

/**
 * Contract under which goods are held by a partner without the ownership passing (conto deposito / call-off stock, conto visione, comodato). The virtual
 * logical warehouse "Deposito presso [partner]" holds the goods at the partner.
 *
 * @property string $agreement_number
 * @property string $partner_id
 * @property Direction $direction
 * @property AgreementType $agreement_type
 * @property FiscalJurisdiction $fiscal_jurisdiction
 * @property string|null $virtual_logical_warehouse_id
 * @property int $statutory_max_days_limit
 * @property bool $auto_invoice_on_expiry
 * @property float|null $min_stock_threshold
 * @property float|null $max_stock_threshold
 * @property AgreementStatus $status
 * @property string|null $created_by
 * @property CarbonInterface|null $deleted_at
 */
final class ConsignmentAndApprovalStockAgreement extends BaseEnterpriseModel
{
    protected $table = 'consignment_stock_agreements';

    protected function casts(): array
    {
        return [
            'direction' => Direction::class,
            'agreement_type' => AgreementType::class,
            'fiscal_jurisdiction' => FiscalJurisdiction::class,
            'status' => AgreementStatus::class,
            'statutory_max_days_limit' => 'integer',
            'auto_invoice_on_expiry' => 'boolean',
            'min_stock_threshold' => 'float',
            'max_stock_threshold' => 'float',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function partner(): BelongsTo
    {
        return $this->belongsTo(Contact::class, 'partner_id');
    }

    /**
     * @return BelongsTo<Warehouse, $this>
     */
    public function virtualWarehouse(): BelongsTo
    {
        return $this->belongsTo(Warehouse::class, 'virtual_logical_warehouse_id');
    }

    /**
     * @return HasMany<ConsignmentStockLotPosition, $this>
     */
    public function lots(): HasMany
    {
        return $this->hasMany(ConsignmentStockLotPosition::class, 'agreement_id');
    }

    /**
     * @return HasMany<ConsignmentConsumptionDeclaration, $this>
     */
    public function declarations(): HasMany
    {
        return $this->hasMany(ConsignmentConsumptionDeclaration::class, 'agreement_id');
    }
}
