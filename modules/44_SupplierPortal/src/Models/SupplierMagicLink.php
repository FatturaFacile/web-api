<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Models;

use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Support\Carbon;

/**
 * A scoped, single-use sign-in link sent to a supplier: it opens the portal on a login, a request for quotation or a
 * purchase order and is exchanged for a session on first use. The token itself lives, hashed, on the portal access token.
 *
 * @property string $id
 * @property string $tenant_id
 * @property string $supplier_id
 * @property string|null $portal_access_token_id
 * @property string $purpose
 * @property string|null $subject_type
 * @property string|null $subject_id
 * @property string|null $sent_to
 * @property string|null $created_by
 * @property Carbon $expires_at
 * @property Carbon|null $redeemed_at
 * @property string|null $redeemed_ip
 * @property Carbon|null $revoked_at
 */
final class SupplierMagicLink extends BaseEnterpriseModel
{
    public const string PurposeLogin = 'login';

    public const string PurposeRfq = 'rfq';

    public const string PurposePurchaseOrder = 'purchase_order';

    public const array Purposes = [self::PurposeLogin, self::PurposeRfq, self::PurposePurchaseOrder];

    protected $table = 'sp_magic_links';

    protected function casts(): array
    {
        return ['expires_at' => 'datetime', 'redeemed_at' => 'datetime', 'revoked_at' => 'datetime'];
    }

    public function isUsable(): bool
    {
        return $this->redeemed_at === null && $this->revoked_at === null && $this->expires_at->isFuture();
    }
}
