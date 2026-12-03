<?php

declare(strict_types=1);

namespace Modules\OmnichannelMessaging\Application\Services;

use Modules\OmnichannelMessaging\Domain\Enums\ApprovalStatus;
use Modules\OmnichannelMessaging\Domain\Enums\HeaderMediaType;
use Modules\OmnichannelMessaging\Domain\Enums\MessageCategory;
use Modules\OmnichannelMessaging\Models\ApprovedMessageTemplate;
use Modules\OmnichannelMessaging\Models\OmnichannelMessagingAccount;

/**
 * Gives a new account the standard utility templates in the five languages (it-CH, de-CH, fr-CH, en, it-IT): invoice with QR-bill, appointment
 * reminder with confirm and reschedule buttons, order ready for pickup and the verification code. Texts live in lang/{it,de,fr,en}/omnichannel_templates.php.
 */
final class DefaultTemplateProvisioner
{
    public const array Locales = ['it-CH', 'de-CH', 'fr-CH', 'en', 'it-IT'];

    /**
     * @return array<string, array{category: MessageCategory, header: HeaderMediaType, placeholders: list<array{index: int, key: string, source: string}>, buttons: list<array{id: string, label_key: string}>}>
     */
    public static function catalog(): array
    {
        return [
            'invoice_qr_bill_dispatch' => [
                'category' => MessageCategory::Utility,
                'header' => HeaderMediaType::DocumentPdf,
                'placeholders' => [
                    ['index' => 1, 'key' => 'customer', 'source' => 'contact.first_name'],
                    ['index' => 2, 'key' => 'number', 'source' => 'entity.number'],
                    ['index' => 3, 'key' => 'amount', 'source' => 'entity.total'],
                    ['index' => 4, 'key' => 'due_date', 'source' => 'entity.due_date'],
                    ['index' => 5, 'key' => 'company', 'source' => 'tenant.name'],
                ],
                'buttons' => [['id' => 'PAY_NOW_TWINT_STRIPE', 'label_key' => 'pay_now']],
            ],
            'appointment_reminder' => [
                'category' => MessageCategory::Utility,
                'header' => HeaderMediaType::None,
                'placeholders' => [
                    ['index' => 1, 'key' => 'customer', 'source' => 'contact.first_name'],
                    ['index' => 2, 'key' => 'title', 'source' => 'entity.title'],
                    ['index' => 3, 'key' => 'date', 'source' => 'entity.date'],
                    ['index' => 4, 'key' => 'time', 'source' => 'entity.time'],
                ],
                'buttons' => [['id' => 'CONFIRM_APPOINTMENT', 'label_key' => 'confirm'], ['id' => 'RESCHEDULE_APPOINTMENT', 'label_key' => 'reschedule']],
            ],
            'order_ready_pickup' => [
                'category' => MessageCategory::Utility,
                'header' => HeaderMediaType::None,
                'placeholders' => [
                    ['index' => 1, 'key' => 'customer', 'source' => 'contact.first_name'],
                    ['index' => 2, 'key' => 'number', 'source' => 'entity.number'],
                    ['index' => 3, 'key' => 'company', 'source' => 'tenant.name'],
                ],
                'buttons' => [['id' => 'CONFIRM_ORDER', 'label_key' => 'confirm']],
            ],
            'otp_verification' => [
                'category' => MessageCategory::Authentication,
                'header' => HeaderMediaType::None,
                'placeholders' => [
                    ['index' => 1, 'key' => 'code', 'source' => 'otp.code'],
                    ['index' => 2, 'key' => 'company', 'source' => 'tenant.name'],
                ],
                'buttons' => [],
            ],
        ];
    }

    /**
     * Creates the missing templates of the account and leaves the ones already there untouched.
     *
     * @return int number of templates created
     */
    public function provision(OmnichannelMessagingAccount $account): int
    {
        $created = 0;

        foreach (self::catalog() as $code => $definition) {
            foreach (self::Locales as $locale) {
                $exists = ApprovedMessageTemplate::query()->where('account_id', $account->id)->where('template_code', $code)->where('locale_code', $locale)->exists();

                if ($exists) {
                    continue;
                }

                $lang = self::langOf($locale);

                ApprovedMessageTemplate::query()->create([
                    'account_id' => $account->id,
                    'template_code' => $code,
                    'external_template_name' => 'ff_'.$code.'_'.strtolower(str_replace('-', '_', $locale)),
                    'category' => $definition['category']->value,
                    'locale_code' => $locale,
                    'header_media_type' => $definition['header']->value,
                    'body_text' => (string) trans('omnichannel_templates.'.$code.'.body', [], $lang),
                    'body_placeholders_schema' => array_map(static fn (array $placeholder): array => $placeholder + ['label' => (string) trans('omnichannel_templates.placeholders.'.$placeholder['key'], [], $lang)], $definition['placeholders']),
                    'interactive_buttons' => array_map(static fn (array $button): array => ['id' => $button['id'], 'type' => 'quick_reply', 'label' => (string) trans('omnichannel_templates.buttons.'.$button['label_key'], [], $lang)], $definition['buttons']),
                    'approval_status' => ApprovalStatus::Approved->value,
                    'is_active' => true,
                ]);

                $created++;
            }
        }

        return $created;
    }

    /**
     * The language file of a template locale: both Italian locales use the Italian text.
     */
    public static function langOf(string $locale): string
    {
        return strtolower(explode('-', $locale)[0]);
    }
}
