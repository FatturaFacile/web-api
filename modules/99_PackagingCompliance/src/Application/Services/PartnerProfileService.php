<?php

declare(strict_types=1);

namespace Modules\PackagingCompliance\Application\Services;

use App\Models\Contact;
use Modules\PackagingCompliance\Application\Exceptions\PackagingComplianceException;
use Modules\PackagingCompliance\Domain\Enums\ConaiStatus;
use Modules\PackagingCompliance\Domain\Enums\DisplayMode;
use Modules\PackagingCompliance\Domain\ValueObjects\CustomerEnvironmentalStatus;
use Modules\PackagingCompliance\Models\PartnerEnvironmentalProfile;

/**
 * The environmental (CONAI) status of the customers and partners.
 */
final class PartnerProfileService
{
    public function find(string $contactId): ?PartnerEnvironmentalProfile
    {
        $this->contact($contactId);

        return PartnerEnvironmentalProfile::query()->where('contact_id', $contactId)->first();
    }

    /**
     * @param  array<string, mixed>  $data
     */
    public function save(string $contactId, array $data, ?string $userId): PartnerEnvironmentalProfile
    {
        $this->contact($contactId);
        $status = (string) $data['conai_status'];
        $plafond = $status === ConaiStatus::EsportatoreAbitualeMod65->value ? (string) ($data['exemption_plafond_percentage'] ?? '0') : '0';

        $profile = PartnerEnvironmentalProfile::query()->where('contact_id', $contactId)->first() ?? new PartnerEnvironmentalProfile(['contact_id' => $contactId, 'created_by' => $userId]);
        $profile->fill([
            'conai_status' => $status,
            'exemption_plafond_percentage' => $plafond,
            'exemption_protocol_reference' => $status === ConaiStatus::EsportatoreAbitualeMod65->value ? ($data['exemption_protocol_reference'] ?? null) : null,
            'exemption_valid_until' => $status === ConaiStatus::EsportatoreAbitualeMod65->value ? ($data['exemption_valid_until'] ?? null) : null,
            'display_mode' => $data['display_mode'] ?? null,
        ])->save();

        return $profile;
    }

    /** The status the strategies read; a customer without a profile is a standard user. */
    public function statusOf(string $contactId): CustomerEnvironmentalStatus
    {
        $profile = PartnerEnvironmentalProfile::query()->where('contact_id', $contactId)->first();

        if ($profile === null) {
            return new CustomerEnvironmentalStatus;
        }

        return new CustomerEnvironmentalStatus(
            ConaiStatus::tryFrom($profile->conai_status) ?? ConaiStatus::StandardUtilizzatore,
            (string) $profile->exemption_plafond_percentage,
            $profile->exemption_protocol_reference,
            $profile->exemption_valid_until?->toDateString(),
            $profile->display_mode === null ? null : DisplayMode::tryFrom($profile->display_mode),
        );
    }

    private function contact(string $contactId): Contact
    {
        return Contact::query()->find($contactId) ?? throw PackagingComplianceException::because('contact_not_found', [], 404);
    }
}
