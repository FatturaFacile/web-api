<?php

declare(strict_types=1);

namespace Modules\Treasury\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\HasMany;

/**
 * A SEPA Direct Debit collection file: one scheme (CORE or B2B) and one requested collection date.
 *
 * @property string $bank_account_id
 * @property string $batch_reference
 * @property string $scheme
 * @property CarbonInterface $collection_date
 * @property string $creditor_identifier
 * @property string|null $cbi_cuc
 * @property string $status
 * @property string $currency
 * @property int $items_count
 * @property string $total_amount
 * @property string|null $message_id
 * @property string|null $xml_content
 * @property string|null $xml_sha256
 * @property bool $prenotification_waived
 * @property CarbonInterface|null $exported_at
 * @property CarbonInterface|null $submitted_at
 */
final class SddCollectionBatch extends BaseEnterpriseModel
{
    public const string DRAFT = 'draft';

    public const string EXPORTED = 'exported';

    public const string SUBMITTED = 'submitted';

    public const string SETTLED = 'settled';

    public const string PARTIALLY_RETURNED = 'partially_returned';

    public const string RETURNED = 'returned';

    public const string CANCELLED = 'cancelled';

    protected $table = 'sdd_collection_batches';

    /**
     * @var list<string>
     */
    protected $hidden = ['xml_content'];

    protected function casts(): array
    {
        return [
            'collection_date' => 'date',
            'total_amount' => 'decimal:2',
            'items_count' => 'integer',
            'prenotification_waived' => 'boolean',
            'exported_at' => 'datetime',
            'submitted_at' => 'datetime',
        ];
    }

    /**
     * @return HasMany<SddCollectionItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(SddCollectionItem::class, 'sdd_collection_batch_id')->orderBy('created_at')->orderBy('id');
    }
}
