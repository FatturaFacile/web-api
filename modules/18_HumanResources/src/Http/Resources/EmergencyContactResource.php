<?php

declare(strict_types=1);

namespace Modules\HumanResources\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;
use Modules\HumanResources\Models\EmployeeEmergencyContact;

/**
 * @property EmployeeEmergencyContact $resource
 */
final class EmergencyContactResource extends JsonResource
{
    /**
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        $contact = $this->resource;

        return [
            'id' => $contact->id,
            'employee_id' => $contact->employee_id,
            'name' => $contact->name,
            'relationship' => $contact->relationship,
            'phone' => $contact->phone,
            'alternate_phone' => $contact->alternate_phone,
            'email' => $contact->email,
            'priority' => $contact->priority,
            'notes' => $contact->notes,
        ];
    }
}
