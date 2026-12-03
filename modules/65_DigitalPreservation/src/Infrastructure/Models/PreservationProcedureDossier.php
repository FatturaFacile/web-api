<?php

declare(strict_types=1);

namespace Modules\DigitalPreservation\Infrastructure\Models;

use App\Models\Concerns\BelongsToTenant;
use App\Support\Database\Concerns\ProtectsRecords;
use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;
use Illuminate\Support\Carbon;
use Modules\DigitalPreservation\Domain\Enums\DossierStatus;

/**
 * Procedure documentation dossier (Verfahrensdokumentation) required by the Swiss GeBüV: organisation, responsibilities,
 * process, technology, security and periodic-check policy of the preservation. Versioned; once approved its content can
 * no longer change, a new version supersedes it.
 *
 * @property string $id
 * @property string $tenant_id
 * @property int $version
 * @property string $title
 * @property string $organisation_description
 * @property string $responsibilities
 * @property string $process_description
 * @property string $technical_description
 * @property string $security_measures
 * @property string $periodic_check_policy
 * @property Carbon $valid_from
 * @property DossierStatus $status
 * @property string $content_sha256
 * @property ?string $approved_by
 * @property ?Carbon $approved_at
 */
class PreservationProcedureDossier extends Model
{
    use BelongsToTenant, HasUuids, ProtectsRecords;

    /**
     * Sections that make up the content hash.
     *
     * @var list<string>
     */
    public const array ContentFields = [
        'title', 'organisation_description', 'responsibilities', 'process_description', 'technical_description',
        'security_measures', 'periodic_check_policy',
    ];

    protected $fillable = [
        'tenant_id', 'version', 'title', 'organisation_description', 'responsibilities', 'process_description',
        'technical_description', 'security_measures', 'periodic_check_policy', 'valid_from', 'status', 'content_sha256',
        'approved_by', 'approved_at',
    ];

    protected function recordProtectionViolation(string $operation): ?string
    {
        $status = DossierStatus::tryFrom((string) $this->getRawOriginal('status')) ?? DossierStatus::Draft;

        return match ($operation) {
            'update' => $status !== DossierStatus::Draft && $this->changesOutside(['status', 'updated_at', 'updated_by'])
                ? 'An approved procedure dossier is immutable: register a new version instead.'
                : null,
            'delete' => $status !== DossierStatus::Draft ? 'An approved procedure dossier cannot be deleted.' : null,
            default => null,
        };
    }

    protected function casts(): array
    {
        return ['version' => 'integer', 'valid_from' => 'date', 'status' => DossierStatus::class, 'approved_at' => 'datetime'];
    }

    /**
     * SHA-256 over the content sections, the version and the validity date.
     */
    public function computeContentHash(): string
    {
        $content = [(int) $this->version, $this->valid_from->toDateString()];

        foreach (self::ContentFields as $field) {
            $content[] = (string) $this->getAttribute($field);
        }

        return hash('sha256', (string) json_encode($content, JSON_UNESCAPED_SLASHES | JSON_UNESCAPED_UNICODE | JSON_THROW_ON_ERROR));
    }
}
