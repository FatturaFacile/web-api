<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Modules\NotaryVertical\Domain\Enums\ChecklistItemType;
use Modules\NotaryVertical\Domain\Enums\ChecklistStatus;

/**
 * Item of the instructional checklist: historical cadastral survey, 20-year mortgage inspection, APE, CDU or a traced payment.
 *
 * @property string $dossier_id
 * @property ChecklistItemType $item_type
 * @property ChecklistStatus $status
 * @property string|null $reference
 * @property CarbonInterface|null $document_date
 * @property string|null $instrument_kind
 * @property string|null $serial_number
 * @property string|null $bank_name
 * @property string|null $amount
 * @property string|null $notes
 */
final class ChecklistItem extends BaseEnterpriseModel
{
    protected $table = 'notary_dossier_checklist_items';

    protected function casts(): array
    {
        return ['item_type' => ChecklistItemType::class, 'status' => ChecklistStatus::class, 'document_date' => 'date', 'amount' => 'decimal:2'];
    }
}
