<?php

declare(strict_types=1);

namespace Modules\ConsignmentStock\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\ConsignmentStock\Domain\Enums\DeclarationStatus;
use Modules\ConsignmentStock\Domain\Enums\DeclarationType;

/**
 * A declaration of the goods consumed by the partner (periodic declaration, shelf count by difference or the invoice at the 365 day expiry) with the FIFO
 * allocation to the lot positions and the invoice (or the purchase order of a passive consignment) it generated.
 *
 * @property string $agreement_id
 * @property DeclarationType $declaration_type
 * @property CarbonInterface $period_date
 * @property string|null $reported_by_user_id
 * @property array<int, array<string, mixed>> $consumed_lines_json
 * @property string|null $generated_invoice_or_self_invoice_id
 * @property string|null $generated_document_type
 * @property float $total_net
 * @property float $total_gross
 * @property DeclarationStatus $status
 * @property string|null $notes
 */
final class ConsignmentConsumptionDeclaration extends BaseEnterpriseModel
{
    protected $table = 'consignment_stock_declarations';

    protected function casts(): array
    {
        return [
            'declaration_type' => DeclarationType::class,
            'status' => DeclarationStatus::class,
            'period_date' => 'date',
            'consumed_lines_json' => 'array',
            'total_net' => 'float',
            'total_gross' => 'float',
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
