<?php

declare(strict_types=1);

namespace Modules\SupplierPortal\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\SupplierPortal\Models\ComplianceOverride;

/**
 * One line of the compliance dossier of a supplier: the requirement and the document that counts for it, with the
 * status (APPROVED, PENDING_REVIEW, REJECTED, EXPIRED or MISSING), the countdown to the expiry, the criticality and
 * whether the line blocks orders and payments. The internal view adds the reviewer notes; the supplier view never
 * carries internal notes. Wraps the row array of SupplierComplianceService::dossier().
 *
 * @property array<string, mixed> $resource
 */
final class DossierRowResource extends JsonResource
{
    /**
     * @param  array<string, mixed>  $resource
     */
    public function __construct($resource, private readonly bool $internal = true, private readonly ?ComplianceOverride $override = null)
    {
        parent::__construct($resource);
    }

    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $row = $this->resource;
        $requirement = $row['requirement'];
        $submission = $row['submission'];
        $pending = $row['pending_renewal'];

        return [
            'requirement' => [
                'id' => $requirement->id,
                'code' => $requirement->code,
                'name' => $requirement->name,
                'name_key' => $requirement->name_key,
                'description_key' => $requirement->description_key,
                'country' => $requirement->country,
                'criticality' => $requirement->criticality,
                'is_mandatory' => $requirement->is_mandatory,
                'requires_expiry' => $requirement->requires_expiry,
                'legal_reference' => $requirement->legal_reference,
                'issuing_authority' => $requirement->issuing_authority,
                'alert_steps' => $requirement->effectiveAlertSteps(),
            ],
            'status' => $row['status'],
            'reason' => $row['reason'],
            'is_blocking' => $row['is_blocking'],
            'days_to_expiry' => $row['days_to_expiry'],
            'override' => $row['is_blocking'] && $this->override !== null ? (new ComplianceOverrideResource($this->override))->resolve() : null,
            'document' => $submission === null ? null : $this->document($submission),
            'pending_renewal' => $pending === null ? null : $this->document($pending),
        ];
    }

    /**
     * @return array<string, mixed>
     */
    private function document(mixed $submission): array
    {
        $data = [
            'id' => $submission->id,
            'verification_status' => $submission->verificationStatus()->value,
            'reference' => $submission->reference,
            'issued_at' => $submission->issued_at?->toDateString(),
            'expires_at' => $submission->expires_at?->toDateString(),
            'days_to_expiry' => $submission->daysToExpiry(),
            'has_file' => $submission->file_path !== null,
            'original_name' => $submission->original_name,
            'mime_type' => $submission->mime_type,
            'file_size' => $submission->file_size,
            'submitted_via' => $submission->submitted_via,
            'reviewed_at' => $submission->reviewed_at?->toIso8601String(),
            'rejection_reason' => $submission->rejection_reason,
            'created_at' => $submission->created_at?->toIso8601String(),
        ];

        if ($this->internal) {
            $data['reviewer_notes'] = $submission->reviewer_notes;
            $data['file_sha256'] = $submission->file_sha256;
            $data['notes'] = $submission->notes;
        }

        return $data;
    }
}
