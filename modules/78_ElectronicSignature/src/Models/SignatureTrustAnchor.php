<?php

declare(strict_types=1);

namespace Modules\ElectronicSignature\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;

/**
 * A certificate of a trust service listed in the EU List of Trusted Lists (`eu_lotl`) or in the Swiss ZertES trusted list
 * (`zertes_tsl`). Public reference data shared by every company, written only by the synchronisation.
 *
 * @property string $id
 * @property string $source
 * @property string|null $country
 * @property string|null $service_name
 * @property string|null $service_type
 * @property bool $qualified
 * @property string $subject_dn
 * @property string|null $subject_key_id
 * @property string $fingerprint_sha256
 * @property string $certificate_pem
 * @property Carbon|null $valid_from
 * @property Carbon|null $valid_to
 * @property Carbon $synced_at
 */
final class SignatureTrustAnchor extends Model
{
    use HasUuids;

    public const string EuLotl = 'eu_lotl';

    public const string ZertesTsl = 'zertes_tsl';

    /** @var list<string> */
    public const array Sources = [self::EuLotl, self::ZertesTsl];

    protected $table = 'signature_trust_anchors';

    protected $guarded = [];

    /**
     * @return array<string, string>
     */
    protected function casts(): array
    {
        return ['qualified' => 'boolean', 'valid_from' => 'datetime', 'valid_to' => 'datetime', 'synced_at' => 'datetime'];
    }
}
