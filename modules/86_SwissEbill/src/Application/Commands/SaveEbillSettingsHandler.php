<?php

declare(strict_types=1);

namespace Modules\SwissEbill\Application\Commands;

use Illuminate\Support\Str;
use Modules\SwissEbill\Domain\Enums\EbillConnectionStatus;
use Modules\SwissEbill\Domain\Exceptions\EbillException;
use Modules\SwissEbill\Domain\Repositories\EbillSettingRepositoryInterface;
use Modules\SwissEbill\Domain\Support\BillerIdValidator;
use Modules\SwissEbill\Models\EbillSetting;

final class SaveEbillSettingsHandler
{
    private const array PLAIN = [
        'ebill_enabled', 'provider', 'channel_protocol', 'api_base_url', 'client_id', 'webhook_auth_mode', 'webhook_mtls_fingerprint',
        'auto_send_on_invoice_issue', 'attach_courtesy_pdf', 'default_ebinterface_version', 'issuer_name',
    ];

    private const array SECRETS = ['client_secret', 'signing_certificate_pem', 'private_key_pem', 'webhook_secret'];

    /**
     * Fields whose change invalidates the last connection test.
     */
    private const array CONNECTION = ['provider', 'channel_protocol', 'api_base_url', 'client_id', 'biller_id'];

    public function __construct(private readonly EbillSettingRepositoryInterface $settings) {}

    /**
     * Saves the settings of the issuer named in the command, or of the default issuer (created on first use).
     *
     * @throws EbillException issuer_not_found
     */
    public function handle(SaveEbillSettingsCommand $command): EbillSetting
    {
        $setting = $command->issuerId === null
            ? $this->settings->currentOrCreate()
            : ($this->settings->forIssuer($command->issuerId) ?? throw new EbillException('issuer_not_found', 'The eBill issuer does not exist.', 404));

        return $this->apply($setting, $command);
    }

    /**
     * Adds another issuer to the company (the first issuer of a company is its default one).
     */
    public function create(SaveEbillSettingsCommand $command): EbillSetting
    {
        return $this->apply($this->settings->createIssuer([]), $command);
    }

    private function apply(EbillSetting $setting, SaveEbillSettingsCommand $command): EbillSetting
    {
        $values = $command->values;
        $connectionChanged = false;

        if (array_key_exists('biller_id', $values)) {
            $biller = $values['biller_id'] === null || $values['biller_id'] === '' ? null : BillerIdValidator::normalize((string) $values['biller_id']);
            $connectionChanged = $biller !== $setting->biller_id;
            $setting->biller_id = $biller;
        }

        foreach (self::PLAIN as $field) {
            if (array_key_exists($field, $values)) {
                $connectionChanged = $connectionChanged || (in_array($field, self::CONNECTION, true) && $this->differs($setting, $field, $values[$field]));
                $setting->{$field} = $values[$field];
            }
        }

        foreach (self::SECRETS as $field) {
            if (isset($values[$field]) && $values[$field] !== '') {
                $setting->{$field} = $values[$field];
                $connectionChanged = $connectionChanged || $field !== 'webhook_secret';
            }
        }

        if (empty($setting->webhook_secret)) {
            $setting->webhook_secret = Str::random(48);
        }

        if ($connectionChanged) {
            $setting->connection_status = EbillConnectionStatus::Untested;
            $setting->last_connection_message = null;
            $setting->last_connection_latency_ms = null;
        }

        $setting->updated_by = $command->userId;

        return $this->settings->save($setting);
    }

    private function differs(EbillSetting $setting, string $field, mixed $value): bool
    {
        $current = $setting->{$field};
        $current = $current instanceof \BackedEnum ? $current->value : $current;

        return (string) $current !== (string) $value;
    }
}
