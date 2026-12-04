<?php

declare(strict_types=1);

namespace Modules\CollaborationWorkspace\Domain\Enums;

/**
 * The external platforms a company connects: Microsoft Teams / Outlook through Entra ID and Graph, the Slack app and Google Workspace.
 */
enum PlatformType: string
{
    case MicrosoftTeamsEntraGraph = 'microsoft_teams_entra_graph';
    case SlackApp = 'slack_app';
    case GoogleWorkspace = 'google_workspace';

    /**
     * The segment of the API routes: teams, slack or google.
     */
    public function slug(): string
    {
        return match ($this) {
            self::MicrosoftTeamsEntraGraph => 'teams',
            self::SlackApp => 'slack',
            self::GoogleWorkspace => 'google',
        };
    }

    public static function fromSlug(string $slug): ?self
    {
        foreach (self::cases() as $case) {
            if ($case->slug() === strtolower($slug)) {
                return $case;
            }
        }

        return self::tryFrom(strtolower($slug));
    }

    /**
     * Whether approval cards, link unfurling and the Copilot chat are delivered on this platform.
     */
    public function isChat(): bool
    {
        return $this !== self::GoogleWorkspace;
    }

    /**
     * The calendar of the platform, when it has one.
     */
    public function calendarProvider(): ?CalendarProvider
    {
        return match ($this) {
            self::MicrosoftTeamsEntraGraph => CalendarProvider::MicrosoftGraphOutlook,
            self::GoogleWorkspace => CalendarProvider::GoogleCalendar,
            self::SlackApp => null,
        };
    }

    /**
     * The audit trail source of an action taken on the platform.
     */
    public function auditChannel(): string
    {
        return match ($this) {
            self::MicrosoftTeamsEntraGraph => 'Microsoft Teams',
            self::SlackApp => 'Slack',
            self::GoogleWorkspace => 'Google Workspace',
        };
    }
}
