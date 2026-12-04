<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Application\Contracts;

use Modules\CollaborationWorkspace\Application\Dto\OAuthResult;
use Modules\CollaborationWorkspace\Application\Exceptions\ChatPlatformException;
use Modules\CollaborationWorkspace\Domain\Enums\OAuthPurpose;
use Modules\CollaborationWorkspace\Domain\Enums\PlatformType;

/**
 * The OAuth2 authorisation code flow of one platform, for the two purposes: an administrator connects the workspace, a user links the personal account.
 */
interface OAuthProvider
{
    public function platform(): PlatformType;

    public function authorizeUrl(OAuthPurpose $purpose, string $state, string $nonce, string $redirectUri): string;

    /**
     * Exchanges the authorisation code; the identity of the person comes from the verified id_token.
     *
     * @throws ChatPlatformException
     */
    public function exchange(OAuthPurpose $purpose, string $code, string $redirectUri, string $nonce): OAuthResult;
}
