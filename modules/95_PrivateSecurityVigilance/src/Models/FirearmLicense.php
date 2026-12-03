<?php

declare(strict_types=1);

namespace Modules\PrivateSecurityVigilance\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Illuminate\Support\Carbon;
use Modules\PrivateSecurityVigilance\Domain\Enums\DocumentType;
use Modules\PrivateSecurityVigilance\Domain\Enums\VerificationStatus;

/**
 * Regulatory document of a guard (decree, carry licence, medical certificate, shooting range qualification).
 *
 * @property string $security_guard_id
 * @property DocumentType $document_type
 * @property string|null $document_number
 * @property string|null $issuing_authority
 * @property Carbon|null $issue_date
 * @property Carbon $expiry_date
 * @property int $grace_days
 * @property VerificationStatus $verification_status
 * @property string|null $attachment_path
 * @property string|null $notes
 * @property SecurityGuard|null $securityGuard
 */
final class FirearmLicense extends BaseEnterpriseModel
{
    protected $table = 'psv_firearm_licenses';

    protected function casts(): array
    {
        return [
            'document_type' => DocumentType::class,
            'verification_status' => VerificationStatus::class,
            'issue_date' => 'date',
            'expiry_date' => 'date',
            'grace_days' => 'integer',
        ];
    }

    /**
     * @return BelongsTo<SecurityGuard, $this>
     */
    public function securityGuard(): BelongsTo
    {
        return $this->belongsTo(SecurityGuard::class, 'security_guard_id');
    }
}
