<?php

declare(strict_types=1);

namespace Modules\Platform\Models;

use Illuminate\Database\Eloquent\Concerns\HasUuids;
use Illuminate\Database\Eloquent\Model;

/**
 * Per-tenant email branding configuration (logo, colors, footer, sender).
 *
 * @property string $id
 * @property string $tenant_id
 * @property string|null $logo_url
 * @property string $primary_color
 * @property string $secondary_color
 * @property string|null $footer_text
 * @property string|null $sender_name
 * @property string|null $sender_email
 */
final class NotificationBrandingSetting extends Model
{
    use HasUuids;

    protected $table = 'notification_branding_settings';

    protected $guarded = [];
}
