<?php

declare(strict_types=1);

namespace App\Models;

use App\Models\Concerns\BelongsToTenant;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Database\Eloquent\Relations\HasMany;
use Illuminate\Database\Eloquent\SoftDeletes;
use Illuminate\Support\Carbon;
use Modules\CustomFields\Concerns\HasCustomFields;
use Modules\CustomFields\Domain\Enums\CustomFieldEntity;
use Modules\Platform\Localization\Infrastructure\Eloquent\FreezesDocumentLocale;

/**
 * @property Carbon $date
 * @property Carbon|null $valid_until
 * @property Carbon|null $signed_at
 */
class Quote extends Model
{
    use BelongsToTenant, FreezesDocumentLocale, HasFactory, HasUuids, SoftDeletes;
    use HasCustomFields;

    protected $fillable = [
        'contact_id',
        'quote_number',
        'date',
        'valid_until',
        'currency',
        'total_net',
        'total_tax',
        'total_gross',
        'status',
        'notes',
        'custom_text',
        'signature_data',
        'signed_at',
        'signed_by',
        'quote_group_uuid',
        'is_current_revision',
        'revision_notes',
        'allow_optional_selection',
    ];

    protected function casts(): array
    {
        return [
            'date' => 'date',
            'signed_at' => 'datetime',
            'total_gross' => 'decimal:2',
            'total_net' => 'decimal:2',
            'total_tax' => 'decimal:2',
            'valid_until' => 'date',
            'is_current_revision' => 'boolean',
            'allow_optional_selection' => 'boolean',
        ];
    }

    /**
     * @return BelongsTo<Contact, $this>
     */
    public function contact(): BelongsTo
    {
        return $this->belongsTo(Contact::class);
    }

    /**
     * @return HasMany<QuoteItem, $this>
     */
    public function items(): HasMany
    {
        return $this->hasMany(QuoteItem::class)->orderBy('id');
    }

    /**
     * @return HasMany<QuoteApprovalRequest, $this>
     */
    public function approvalRequests(): HasMany
    {
        return $this->hasMany(QuoteApprovalRequest::class)->orderBy('level');
    }

    /**
     * @return HasMany<QuoteSignatureRequest, $this>
     */
    public function signatureRequests(): HasMany
    {
        return $this->hasMany(QuoteSignatureRequest::class);
    }

    public function customFieldEntity(): CustomFieldEntity
    {
        return CustomFieldEntity::Quote;
    }
}
