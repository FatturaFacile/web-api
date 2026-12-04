<?php

declare(strict_types=1);

namespace Modules\Platform\Services;

use Modules\Platform\Models\NotificationBrandingSetting;
use Modules\Platform\Models\NotificationEmailTemplate;

/**
 * Renders localized transactional email templates with safe variable interpolation and tenant branding.
 */
final class EmailTemplateRenderer
{
    /**
     * @param  array<string, mixed>  $variables
     * @return array{subject: string, html: string, text: string, sender_name: string|null, sender_email: string|null}
     */
    public function render(string $eventKey, string $locale, ?string $tenantId = null, array $variables = []): array
    {
        $template = $this->resolveTemplate($eventKey, $locale, $tenantId);
        $branding = $tenantId !== null
            ? NotificationBrandingSetting::query()->where('tenant_id', $tenantId)->first()
            : null;

        $subject = $this->interpolate($template?->subject ?? $eventKey, $variables, false);
        $bodyHtml = $this->interpolate($template?->body_html ?? '<p>{{ message }}</p>', $variables, true);
        $bodyText = $this->interpolate(
            $template?->body_text ?? strip_tags($bodyHtml),
            $variables,
            false
        );

        $wrappedHtml = $this->wrapWithBranding($bodyHtml, $branding);

        return [
            'subject' => $subject,
            'html' => $wrappedHtml,
            'text' => $bodyText,
            'sender_name' => $branding?->sender_name,
            'sender_email' => $branding?->sender_email,
        ];
    }

    public function resolveTemplate(string $eventKey, string $locale, ?string $tenantId = null): ?NotificationEmailTemplate
    {
        if ($tenantId !== null) {
            $tenantTemplate = NotificationEmailTemplate::query()
                ->where('tenant_id', $tenantId)
                ->where('event_key', $eventKey)
                ->where('locale', $locale)
                ->where('is_active', true)
                ->first();

            if ($tenantTemplate !== null) {
                return $tenantTemplate;
            }
        }

        return NotificationEmailTemplate::query()
            ->whereNull('tenant_id')
            ->where('event_key', $eventKey)
            ->whereIn('locale', [$locale, 'en', 'it'])
            ->where('is_active', true)
            ->orderByRaw('CASE WHEN locale = ? THEN 0 WHEN locale = ? THEN 1 ELSE 2 END', [$locale, 'en'])
            ->first();
    }

    /**
     * @param  array<string, mixed>  $variables
     */
    public function interpolate(string $content, array $variables, bool $escapeHtml): string
    {
        return (string) preg_replace_callback('/\{\{\s*([a-zA-Z0-9_.-]+)\s*\}\}/', static function (array $matches) use ($variables, $escapeHtml): string {
            $key = $matches[1];
            $value = data_get($variables, $key, '');
            $stringValue = is_scalar($value) ? (string) $value : '';

            return $escapeHtml ? htmlspecialchars($stringValue, ENT_QUOTES | ENT_SUBSTITUTE, 'UTF-8') : $stringValue;
        }, $content);
    }

    private function wrapWithBranding(string $bodyHtml, ?NotificationBrandingSetting $branding): string
    {
        $primary = htmlspecialchars($branding?->primary_color ?? '#1890ff', ENT_QUOTES, 'UTF-8');
        $secondary = htmlspecialchars($branding?->secondary_color ?? '#001529', ENT_QUOTES, 'UTF-8');
        $logoHtml = $branding?->logo_url !== null && $branding->logo_url !== ''
            ? '<img src="'.htmlspecialchars($branding->logo_url, ENT_QUOTES, 'UTF-8').'" alt="Logo" style="max-height:40px;display:block;">'
            : '<span style="color:#ffffff;font-weight:700;font-size:18px;">FatturaFacile</span>';
        $footer = $branding?->footer_text !== null && $branding->footer_text !== ''
            ? htmlspecialchars($branding->footer_text, ENT_QUOTES, 'UTF-8')
            : 'FatturaFacile ERP';

        return <<<HTML
<!DOCTYPE html>
<html>
<body style="margin:0;padding:0;background-color:#f5f7fa;font-family:Arial,sans-serif;">
  <table width="100%" cellpadding="0" cellspacing="0" style="padding:24px 0;">
    <tr>
      <td align="center">
        <table width="600" cellpadding="0" cellspacing="0" style="background:#ffffff;border-radius:8px;overflow:hidden;border:1px solid #e8e8e8;">
          <tr>
            <td style="background:{$secondary};padding:16px 24px;border-bottom:3px solid {$primary};">
              {$logoHtml}
            </td>
          </tr>
          <tr>
            <td style="padding:24px;color:#262626;font-size:14px;line-height:1.6;">
              {$bodyHtml}
            </td>
          </tr>
          <tr>
            <td style="background:#fafafa;padding:16px 24px;color:#8c8c8c;font-size:12px;border-top:1px solid #f0f0f0;">
              {$footer}
            </td>
          </tr>
        </table>
      </td>
    </tr>
  </table>
</body>
</html>
HTML;
    }
}
