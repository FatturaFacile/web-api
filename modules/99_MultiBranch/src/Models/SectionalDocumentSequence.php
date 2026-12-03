<?php

declare(strict_types=1);

namespace Modules\MultiBranch\Models;

use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\MultiBranch\Domain\Enums\SequenceDocumentType;

/**
 * Numbering of one document type of one branch (and, in Italy, of one separate VAT activity) in one fiscal year.
 *
 * @property string $branch_id
 * @property string|null $separate_vat_activity_art36_id
 * @property SequenceDocumentType $document_type
 * @property int $fiscal_year
 * @property string $prefix_pattern
 * @property int $padding_length
 * @property int $current_last_number
 * @property CarbonInterface|null $last_issued_document_date
 * @property bool $strict_chronological_lock
 * @property string|null $sdi_series_code
 */
final class SectionalDocumentSequence extends BaseEnterpriseModel
{
    protected $table = 'sectional_document_sequences';

    protected function casts(): array
    {
        return [
            'document_type' => SequenceDocumentType::class,
            'fiscal_year' => 'integer',
            'padding_length' => 'integer',
            'current_last_number' => 'integer',
            'last_issued_document_date' => 'date:Y-m-d',
            'strict_chronological_lock' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<CompanyBranchLocation, $this>
     */
    public function branch(): BelongsTo
    {
        return $this->belongsTo(CompanyBranchLocation::class, 'branch_id');
    }

    /**
     * @return BelongsTo<SeparateVatActivityArt36, $this>
     */
    public function vatActivity(): BelongsTo
    {
        return $this->belongsTo(SeparateVatActivityArt36::class, 'separate_vat_activity_art36_id');
    }
}
