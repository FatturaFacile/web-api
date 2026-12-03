<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Models;

use App\Models\User;
use Carbon\CarbonInterface;
use Enterprise\Foundation\Models\BaseEnterpriseModel;
use Illuminate\Database\Eloquent\Relations\BelongsTo;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * The verified link between an ERP user and an account of a chat or directory platform (OAuth2 / OpenID Connect). Only a linked, verified identity
 * may decide an approval card, open a link preview or ask the Copilot from the chat; the delegated tokens serve the calendar sync of that user.
 *
 * @property string $id
 * @property string|null $tenant_id
 * @property string $user_id
 * @property PlatformType $platform_type
 * @property string $external_user_id
 * @property string|null $external_email
 * @property array<string, mixed>|null $encrypted_oauth_tokens_json
 * @property CarbonInterface|null $verified_at
 */
final class CollaborationUserIdentity extends BaseEnterpriseModel
{
    protected $table = 'collaboration_user_identities';

    /** @var list<string> */
    protected $hidden = ['encrypted_oauth_tokens_json'];

    /** @var list<string> */
    protected array $auditExclude = ['encrypted_oauth_tokens_json'];

    protected function casts(): array
    {
        return [
            'platform_type' => PlatformType::class,
            'encrypted_oauth_tokens_json' => 'encrypted:array',
            'verified_at' => 'datetime',
        ];
    }

    /** @return BelongsTo<User, $this> */
    public function user(): BelongsTo
    {
        return $this->belongsTo(User::class, 'user_id');
    }

    public function token(string $key): ?string
    {
        $value = ($this->encrypted_oauth_tokens_json ?? [])[$key] ?? null;

        return is_string($value) && $value !== '' ? $value : null;
    }
}
