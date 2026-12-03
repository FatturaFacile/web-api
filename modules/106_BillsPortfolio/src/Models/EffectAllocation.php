<?php

declare(strict_types=1);

namespace Modules\BillsPortfolio\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\Invoicing\Models\InvoiceInstallment;

/**
 * The schedule item an effect settles: an installment of a customer invoice covered by the effect (Coperto da Effetto), a supplier open item covered by a
 * payable bill, or a supplier open item offset by the endorsement of a receivable effect. A reversed allocation (return of the effect) stays as history.
 *
 * @property string $portfolio_effect_id
 * @property string $kind
 * @property string|null $invoice_installment_id
 * @property string|null $invoice_id
 * @property string|null $ap_open_item_id
 * @property string|null $supplier_payment_id
 * @property string $amount
 * @property CarbonInterface|null $reversed_at
 */
final class EffectAllocation extends BaseEnterpriseModel
{
    public const string COVERS_RECEIVABLE = 'COVERS_RECEIVABLE';

    public const string COVERS_PAYABLE = 'COVERS_PAYABLE';

    public const string ENDORSEMENT_OFFSET = 'ENDORSEMENT_OFFSET';

    protected $table = 'portfolio_effect_allocations';

    protected function casts(): array
    {
        return ['amount' => 'decimal:2', 'reversed_at' => 'datetime'];
    }

    /** @return BelongsTo<PortfolioEffect, $this> */
    public function effect(): BelongsTo
    {
        return $this->belongsTo(PortfolioEffect::class, 'portfolio_effect_id');
    }

    /** @return BelongsTo<InvoiceInstallment, $this> */
    public function installment(): BelongsTo
    {
        return $this->belongsTo(InvoiceInstallment::class, 'invoice_installment_id');
    }
}
