<?php

declare(strict_types=1);

namespace Modules\NotaryVertical\Domain\Enums;

use Modules\NotaryVertical\Domain\Enums\Concerns\HasValues;

/**
 * Workflow of the deed dossier. The stipulation and the MUI registration move the dossier through their own actions; the other steps go through
 * the transition endpoint.
 */
enum DossierStatus: string
{
    use HasValues;

    case DRAFT = 'draft';
    case DUE_DILIGENCE = 'due_diligence';
    case READY_FOR_DEED = 'ready_for_deed';
    case STIPULATED = 'stipulated';
    case REGISTERED_MUI = 'registered_mui';
    case TRANSCRIBED = 'transcribed';
    case ARCHIVED = 'archived';

    /**
     * @return list<self>
     */
    public function next(): array
    {
        return match ($this) {
            self::DRAFT => [self::DUE_DILIGENCE],
            self::DUE_DILIGENCE => [self::DRAFT, self::READY_FOR_DEED],
            self::READY_FOR_DEED => [self::DUE_DILIGENCE, self::STIPULATED],
            self::STIPULATED => [self::REGISTERED_MUI],
            self::REGISTERED_MUI => [self::TRANSCRIBED],
            self::TRANSCRIBED => [self::ARCHIVED],
            self::ARCHIVED => [],
        };
    }

    public function canMoveTo(self $target): bool
    {
        return in_array($target, $this->next(), true);
    }

    /** The deed is signed: the dossier content and the repertory entry are frozen. */
    public function isStipulated(): bool
    {
        return in_array($this, [self::STIPULATED, self::REGISTERED_MUI, self::TRANSCRIBED, self::ARCHIVED], true);
    }
}
